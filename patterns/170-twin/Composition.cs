namespace InstantPayments.Lessons.Operations.Composition;

public sealed class ReceiptReader(Func<string,string> read)
{
    public string Read(string id) => read(id);
}
public sealed class ReceiptExporter(ReceiptReader twin)
{
    public string Export(string id) => string.Join(',', id, twin.Read(id));
}
