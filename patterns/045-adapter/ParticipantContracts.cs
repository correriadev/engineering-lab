namespace InstantPayments.Lessons.Core.Contracts;

public enum Outcome { Unknown, Rejected, Settled }
public sealed record ExternalResult(string Id, long Cents, Outcome Outcome);

public static class Boundary
{
    public static Outcome Translate(string code) => code switch
    {
        "SET" => Outcome.Settled,
        "REJ" => Outcome.Rejected,
        _ => Outcome.Unknown
    };

    public static ExternalResult ProviderA(string id, long cents, string code)
        => new(id, cents, Translate(code));

    public static ExternalResult ProviderB(string id, decimal reais, string code) =>
        new(id, Initiation.Money.FromReais(reais).Cents, code switch
        {
            "approved" => Outcome.Settled,
            "denied" => Outcome.Rejected,
            _ => Outcome.Unknown
        });
}
