using InstantPayments.Lessons.Operations.Composition;

namespace InstantPayments.Lessons.Operations.Tests;

public class CompositionTests
{

    [Fact, Trait("Pattern", "Clean Architecture")]
    public void Monetary_rule_has_no_http_or_persistence_parameter()
    {
        var method = typeof(Balance).GetMethod(nameof(Balance.Reserve))!;
        Assert.Equal(typeof(long), Assert.Single(method.GetParameters()).ParameterType);
        void CoupledRule(HttpRequestMessage request, Balance balance) =>
            balance.Reserve(long.Parse(request.Headers.GetValues("amount").Single()));
        using var transport = new HttpRequestMessage(); var account = new Balance(10000);
        Assert.Throws<InvalidOperationException>(() => CoupledRule(transport, account));
        account.Reserve(8000); Assert.Equal(2000, account.Available);
    }
}
