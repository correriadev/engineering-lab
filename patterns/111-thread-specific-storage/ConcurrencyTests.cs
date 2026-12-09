namespace InstantPayments.Lessons.Operations.Tests;

public class ConcurrencyTests
{

    [Fact, Trait("Pattern", "Thread-Specific Storage")]
    public void Logical_context_can_be_carried_to_another_thread()
    {
        using var byThread = new ThreadLocal<string?>(); var operation = new AsyncLocal<string?>();
        operation.Value = "P1"; byThread.Value = "P1";
        var context = ExecutionContext.Capture()!;
        string? logical = null, physical = null;
        var thread = new Thread(() => ExecutionContext.Run(context, _ => {
            logical = operation.Value; physical = byThread.Value;
        }, null));
        thread.Start(); thread.Join();
        Assert.Equal("P1", logical); Assert.Null(physical);
    }
}
