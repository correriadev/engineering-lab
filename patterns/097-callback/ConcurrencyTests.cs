namespace InstantPayments.Lessons.Operations.Tests;

public class ConcurrencyTests
{

    [Fact, Trait("Pattern", "Callback")]
    public void Response_is_bound_to_the_original_payment_identity()
    {
        var statuses = new Dictionary<string,string>(); string selected = "a";
        Action<string> Bind(string id) => status => statuses[id] = status;
        var delivered = Bind(selected);
        Action<string> lateBinding = status => statuses[selected] = status;
        selected = "b"; delivered("settled");
        Assert.Equal("settled", statuses["a"]); Assert.False(statuses.ContainsKey("b"));
        lateBinding("settled"); Assert.Equal("settled", statuses["b"]);
    }
}
