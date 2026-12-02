namespace Pix.Participant;

public static class SettlementRoutes
{
    public static void MapSettlements(this WebApplication app, ParticipantStore store)
    {
        var settlements = app.SettlementRoutesWithTrace();
        settlements.MapGet("/{endToEndId}", (string endToEndId) =>
        {
            var result = store.Query(endToEndId);
            if (result.Unavailable) return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            return result.Settlement is null ? Results.NotFound() : Results.Ok(result.Settlement);
        });

        settlements.MapPut("/{endToEndId}", async (string endToEndId, Instruction instruction, HttpContext context) =>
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
    }
}
