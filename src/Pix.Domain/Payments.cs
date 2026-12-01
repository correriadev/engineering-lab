namespace Pix.Domain;

public sealed class PixRuleException(string code) : Exception(code)
{
    public string Code { get; } = code;
}

public sealed record PaymentRequest(string Pagador, string Recebedor, long ValorCentavos)
{
    public string? PixKey { get; init; }

    public void Validate()
    {
        PixRules.RequireIdentifier(Pagador, 100);
        PixRules.RequireIdentifier(Recebedor, 100);
        PixRules.RequirePositive(ValorCentavos);
        if (PixKey is not null) PixRules.RequireIdentifier(PixKey, 128);
        if (Pagador == Recebedor)
            throw new PixRuleException("mesma_conta");
    }
}

public sealed record Payment(Guid PaymentId, string EndToEndId, string Pagador, string Recebedor,
    long ValorCentavos, string Status)
{
    public string? OriginalEndToEndId { get; init; }
    public string? PixKey { get; init; }
}

public static class PixRules
{
    public const string Accepted = "aceito";
    public const string Unknown = "em_conciliacao";
    public const string Settled = "liquidado";
    public const string Rejected = "rejeitado";

    public static bool IsTerminal(string status) => status is Settled or Rejected;

    public static void RequireIdentifier(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > maxLength ||
            value != value.Trim() || value.Any(char.IsControl))
            throw new PixRuleException("identificador_invalido");
    }

    public static void RequirePositive(long cents)
    {
        if (cents <= 0)
            throw new PixRuleException("valor_invalido");
    }

    public static void RequireResult(string status)
    {
        if (status is not (Unknown or Settled or Rejected))
            throw new PixRuleException("resultado_invalido");
    }
}
