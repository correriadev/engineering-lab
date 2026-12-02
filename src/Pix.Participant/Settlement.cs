namespace Pix.Participant;

public sealed record Instruction(string Payer, string Receiver, long AmountCents, string? OriginalEndToEndId = null)
{
    public bool IsValid => IsIdentity(Payer) && IsIdentity(Receiver) && AmountCents > 0 &&
        (OriginalEndToEndId is null || IsIdentity(OriginalEndToEndId));

    public static bool IsIdentity(string? value) =>
        !string.IsNullOrWhiteSpace(value) && value.Length <= 128 && value == value.Trim();
}

public sealed record Settlement(string EndToEndId, string Payer, string Receiver, long AmountCents,
    string Status, string? OriginalEndToEndId)
{
    public bool Matches(Instruction command) =>
        Payer == command.Payer && Receiver == command.Receiver &&
        AmountCents == command.AmountCents && OriginalEndToEndId == command.OriginalEndToEndId;
}

public sealed record ReceiverRule(string Mode, bool QueriesBlocked = false);
public sealed record LegacyReceiverRule(string Modo, bool ConsultasBloqueadas = false);
public sealed record Submission(Settlement Settlement, bool LostResponse, bool Conflict);
public sealed record Lookup(Settlement? Settlement, bool Unavailable);
