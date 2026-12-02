using Pix.Participant;

var builder = WebApplication.CreateBuilder(args);
var store = new ParticipantStore(builder.Configuration["Participant:DbPath"] ?? "participant.db");
store.Initialize();
var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGet("/statement", () => Results.Ok(store.Statement()));
app.MapPut("/lab/rules/{receiver}", (string receiver, ReceiverRule rule) =>
{
    if (!Instruction.IsIdentity(receiver) || rule.Mode is not ("normal" or "reject" or "lose_response"))
        return Results.BadRequest(new { error = "invalid_rule" });
    store.SetRule(receiver, rule);
    return Results.NoContent();
});

// Older lab clients can continue managing the same persisted rules and statement.
app.MapGet("/extrato", () => Results.Ok(store.Statement().Select(LegacySettlement.From)));
app.MapPut("/lab/regras/{recebedor}", (string recebedor, LegacyReceiverRule rule) =>
{
    if (!Instruction.IsIdentity(recebedor) || rule.Modo is not ("normal" or "rejeitar" or "perder_resposta"))
        return Results.BadRequest(new { erro = "regra_invalida" });
    var mode = rule.Modo switch { "rejeitar" => "reject", "perder_resposta" => "lose_response", _ => "normal" };
    store.SetRule(recebedor, new ReceiverRule(mode, rule.ConsultasBloqueadas));
    return Results.NoContent();
});

app.MapSettlements(store);
app.MapLegacySettlements(store);
app.MapPixDirectory();
app.Run();
