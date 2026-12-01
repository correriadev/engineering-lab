using Pix.Participant;

var builder = WebApplication.CreateBuilder(args);
var store = new ParticipantStore(builder.Configuration["Participant:DbPath"] ?? "participant.db");
store.Initialize();
var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGet("/extrato", () => Results.Ok(store.Statement()));
app.MapPut("/lab/regras/{recebedor}", (string recebedor, ReceiverRule rule) =>
{
    if (!Instruction.IsIdentity(recebedor) || rule.Modo is not ("normal" or "rejeitar" or "perder_resposta"))
        return Results.BadRequest(new { erro = "regra_invalida" });
    store.SetRule(recebedor, rule);
    return Results.NoContent();
});

app.MapGet("/liquidacoes/{endToEndId}", (string endToEndId) =>
{
    var result = store.Query(endToEndId);
    if (result.Unavailable) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    return result.Settlement is null ? Results.NotFound() : Results.Ok(result.Settlement);
});

app.MapPut("/liquidacoes/{endToEndId}", async (string endToEndId, Instruction instruction, HttpContext context) =>
{
    if (!Instruction.IsIdentity(endToEndId) || !instruction.IsValid)
        return Results.BadRequest(new { erro = "instrucao_invalida" });
    var result = store.Submit(endToEndId, instruction);
    if (result.Conflict) return Results.Conflict(new { erro = "identidade_reutilizada" });
    if (result.LostResponse)
    {
        // Persist first; emit an incomplete HTTP body so clients observe a transport failure.
        context.Response.ContentType = "application/json";
        context.Response.ContentLength = 128;
        await context.Response.WriteAsync("{");
        await context.Response.Body.FlushAsync();
        context.Abort();
        return Results.Empty;
    }
    return Results.Ok(result.Settlement);
});
app.MapPixDirectory();
app.Run();
