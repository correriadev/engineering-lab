namespace Pix.Domain;

public sealed class PixRuleException(string code) : Exception(code)
{
    public string Code { get; } = code;
}

public sealed record PaymentRequest(string Payer, string Receiver, long AmountCents)
{
    public string? PixKey { get; init; }

    public void Validate()
    {
        PixRules.RequireIdentifier(Payer, 100);
        PixRules.RequireIdentifier(Receiver, 100);
        PixRules.RequirePositive(AmountCents);
        if (PixKey is not null) PixRules.RequireIdentifier(PixKey, 128);
        if (Payer == Receiver)
            throw new PixRuleException("same_account");
    }
}

public sealed record Payment(Guid PaymentId, string EndToEndId, string Payer, string Receiver,
    long AmountCents, string Status)
{
    public string? OriginalEndToEndId { get; init; }
    public string? PixKey { get; init; }
}

public static class PixRules
{
    public const string Accepted = "accepted";
    public const string Unknown = "reconciling";
    public const string Settled = "settled";
    public const string Rejected = "rejected";

    // Existing databases retain their original status values across upgrades.
    public static string FromStoredStatus(string status) => status switch
    {
        "aceito" => Accepted, "em_conciliacao" => Unknown,
        "liquidado" => Settled, "rejeitado" => Rejected, _ => status
    };

    public static string ToStoredStatus(string status) => status switch
    {
        Accepted => "aceito", Unknown => "em_conciliacao",
        Settled => "liquidado", Rejected => "rejeitado", _ => status
    };

    public static bool IsTerminal(string status) => status is Settled or Rejected;

    public static void RequireIdentifier(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > maxLength ||
            value != value.Trim() || value.Any(char.IsControl))
            throw new PixRuleException("invalid_identifier");
    }

    public static void RequirePositive(long cents)
    {
        if (cents <= 0)
            throw new PixRuleException("invalid_amount");
    }

    public static void RequireResult(string status)
    {
        if (status is not (Unknown or Settled or Rejected))
            throw new PixRuleException("invalid_result");
    }
}
