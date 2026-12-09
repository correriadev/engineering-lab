using System.Data;
using Pix.Lessons.Operations.Composition;

namespace Pix.Lessons.Operations.Tests;

public class CompositionTests
{

    [Fact, Trait("Pattern", "Delegation")]
    public void Channels_delegate_key_normalization_to_one_type()
    {
        string[] inputs = [" PAY@EXAMPLE ", "Pay@Example"];
        Assert.Single(inputs.Select(x => new PixKey(x)).Distinct());
        string HttpAdapter(string input) => input.Trim().ToLowerInvariant();
        string WorkerAdapter(string input) => input.Trim();
        Assert.NotEqual(HttpAdapter(inputs[0]), WorkerAdapter(inputs[0]));
    }
}
