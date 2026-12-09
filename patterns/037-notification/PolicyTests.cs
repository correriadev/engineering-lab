using InstantPayments.Lessons.Core.Policies;
using Policy = InstantPayments.Lessons.Core.Policies.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public class PolicyTests
{

    [Fact]
    public void NotificationReportsAllProblemsBeforeApplyingEffects()
    {
        var input = new Request("P1", "", 8000, Active: false);
        var wallet = new Wallet(10000);
        var errors = Policy.Validate([input]);
        if (errors.Count == 0) wallet.Reserve(input.Cents);
        Assert.Equal(10000, wallet.Available);
        Assert.Equal(new[] { "destination", "inactive" }, errors.Select(e => e.Field));

        Issue? ReserveBeforeValidation(Request r)
        {
            wallet.Reserve(r.Cents);
            return Policy.Validate([r]).FirstOrDefault();
        }
        Assert.Equal("destination", ReserveBeforeValidation(input)?.Field);
        Assert.Equal(2000, wallet.Available);
    }
}
