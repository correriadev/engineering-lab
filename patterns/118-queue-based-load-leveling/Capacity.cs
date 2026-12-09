namespace InstantPayments.Lessons.Operations.Capacity;

// A single-writer teaching spool. One pending file per accepted receipt, retained across restarts.
public sealed class ReceiptSpool
{
    private readonly string directory;
    public ReceiptSpool(string directory) { this.directory = directory; Directory.CreateDirectory(directory); }
    public void Add(Guid id)
    {
        var pending = Path.Combine(directory, id + ".pending");
        using var file = new FileStream(pending, FileMode.OpenOrCreate, FileAccess.Write);
        file.Flush(true);
    }
    public Guid[] Pending() => Directory.GetFiles(directory, "*.pending")
        .Select(f => Guid.Parse(Path.GetFileNameWithoutExtension(f))).ToArray();
    public void Ack(Guid id) => File.Delete(Path.Combine(directory, id + ".pending"));
}
