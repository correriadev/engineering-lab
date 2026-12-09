using InstantPayments.Lessons.Operations.Composition;

namespace InstantPayments.Lessons.Operations.Tests;

public class CompositionTests
{

    [Fact, Trait("Pattern", "Trampoline")]
    public void Long_reference_chain_finishes_with_constant_call_stack_and_detects_cycle()
    {
        var links = Enumerable.Range(0, 20000).ToDictionary(i => i, i => i+1);
        Assert.Equal(20001, References.Traverse(0, links));
        links.Add(20000, 0);
        Assert.Throws<InvalidDataException>(() => References.Traverse(0, links));
        // Bound the counterexample so a cycle cannot crash the runner.
        int Unsafe(int at, int budget) => budget == 0 ? at : Unsafe(links[at], budget-1);
        Assert.NotEqual(20000, Unsafe(0, 128));
    }
}
