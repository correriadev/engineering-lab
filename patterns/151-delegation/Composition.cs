namespace Pix.Lessons.Operations.Composition;

public readonly record struct PixKey
{
    public string Value { get; }
    public PixKey(string text) => Value = text.Trim().ToLowerInvariant();
}
