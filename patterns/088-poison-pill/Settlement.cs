namespace InstantPayments.Lessons.Core.Settlement;

public abstract record ExportItem
{
    public sealed record Payment(string Id) : ExportItem;
    public sealed record Stop : ExportItem;
}
public sealed class ExportWorker
{
    private readonly Queue<ExportItem> items = [];
    private bool closing;
    public bool Submit(string id)
    {
        if (closing) return false;
        items.Enqueue(new ExportItem.Payment(id));
        return true;
    }
    public void Close()
    {
        if (closing) return;
        closing = true;
        items.Enqueue(new ExportItem.Stop());
    }
    public IEnumerable<string> Drain()
    {
        while (items.TryDequeue(out var item))
        {
            if (item is ExportItem.Stop) yield break;
            yield return ((ExportItem.Payment)item).Id;
        }
    }
}
