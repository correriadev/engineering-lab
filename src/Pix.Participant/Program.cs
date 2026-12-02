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

app.MapSettlements(store);
app.MapPixDirectory();
app.Run();
