namespace Pix.Participant;

public sealed record Instruction(string Pagador, string Recebedor, long ValorCentavos, string? OriginalEndToEndId = null)
{
    public bool IsValid => IsIdentity(Pagador) && IsIdentity(Recebedor) && ValorCentavos > 0 &&
        (OriginalEndToEndId is null || IsIdentity(OriginalEndToEndId));

    public static bool IsIdentity(string? value) =>
        !string.IsNullOrWhiteSpace(value) && value.Length <= 128 && value == value.Trim();
}

public sealed record Settlement(string EndToEndId, string Pagador, string Recebedor, long ValorCentavos,
    string Status, string? OriginalEndToEndId)
{
    public bool Matches(Instruction command) =>
        Pagador == command.Pagador && Recebedor == command.Recebedor &&
        ValorCentavos == command.ValorCentavos && OriginalEndToEndId == command.OriginalEndToEndId;
}

public sealed record ReceiverRule(string Modo, bool ConsultasBloqueadas = false);
public sealed record Submission(Settlement Settlement, bool LostResponse, bool Conflict);
public sealed record Lookup(Settlement? Settlement, bool Unavailable);
