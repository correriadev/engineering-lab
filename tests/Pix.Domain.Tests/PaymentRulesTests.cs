using Pix.Domain;
using Xunit;

namespace Pix.Domain.Tests;

public sealed class PaymentRulesTests
{
    [Theory]
    [InlineData(1L)]
    [InlineData(8000L)]
    [InlineData(long.MaxValue)]
    public void Initiation_preserves_every_cent(long value)
    {
        var request = new PaymentRequest("account-a", "external-b", value);
        request.Validate();
        Assert.Equal(value, request.AmountCents);
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(-1L)]
    [InlineData(long.MinValue)]
    public void Payment_and_refund_amounts_must_be_positive(long invalid)
    {
        var request = new PaymentRequest("account-a", "external-b", invalid);
        Assert.Equal("invalid_amount", Assert.Throws<PixRuleException>(request.Validate).Code);
        Assert.Equal("invalid_amount", Assert.Throws<PixRuleException>(() => PixRules.RequirePositive(invalid)).Code);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("account\nexternal")]
    [InlineData("account-a ")]
    public void Ambiguous_identity_is_rejected_before_a_transaction_is_created(string invalid)
    {
        var request = new PaymentRequest("account-a", invalid, 100);
        Assert.Equal("invalid_identifier", Assert.Throws<PixRuleException>(request.Validate).Code);
    }

    [Fact]
    public void Identifier_length_limit_prevents_SQL_truncation()
    {
        new PaymentRequest(new string('a', 100), "external-b", 1).Validate();
        Assert.Throws<PixRuleException>(() => new PaymentRequest(new string('a', 101), "external-b", 1).Validate());
        Assert.Throws<PixRuleException>(() => (new PaymentRequest("a","b",1) { PixKey = new string('k',129) }).Validate());
    }

    [Fact]
    public void Source_and_destination_accounts_must_differ_in_this_sample()
    {
        var request = new PaymentRequest("account-a", "account-a", 8000);
        Assert.Equal("same_account", Assert.Throws<PixRuleException>(request.Validate).Code);
    }

    [Theory]
    [InlineData(PixRules.Settled, true)]
    [InlineData(PixRules.Rejected, true)]
    [InlineData(PixRules.Unknown, false)]
    public void Inconclusive_result_preserves_reconciliation_flow(string result, bool terminal)
    {
        PixRules.RequireResult(result);
        Assert.Equal(terminal, PixRules.IsTerminal(result));
    }

    [Theory]
    [InlineData(PixRules.Accepted)]
    [InlineData("paid")]
    [InlineData("")]
    public void Unknown_transport_result_does_not_authorize_transition(string result)
    {
        Assert.Equal("invalid_result", Assert.Throws<PixRuleException>(() => PixRules.RequireResult(result)).Code);
    }
}
