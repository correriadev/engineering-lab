namespace InstantPayments.Lessons.Operations.Capacity;

public sealed class ExportPacer(int perTick)
{
    private readonly Queue<Action> exports = new();
    public void Submit(Action action) => exports.Enqueue(action);
    public void Tick()
    {
        for (int i = 0; i < perTick && exports.TryDequeue(out var item); i++) item();
    }
}
