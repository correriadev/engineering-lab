using InstantPayments.Lessons.Operations.Closing;

namespace InstantPayments.Lessons.Operations.Tests;

public class ClosingTests
{

    [Fact, Trait("Pattern", "Iterator")]
    public void Watermark_and_cursor_preserve_page_membership_after_insert()
    {
        List<int> ids = [2, 3, 4];
        using var it = StatementPages.Read(ids, 2).GetEnumerator();
        Assert.True(it.MoveNext());
        Assert.Equal(new[] { 2, 3 }, it.Current);
        ids.Insert(0, 1); ids.Add(5);
        Assert.True(it.MoveNext());
        Assert.Equal(new[] { 4 }, it.Current);
        Assert.False(it.MoveNext());
        Assert.Equal(new[] { 3, 4 }, ids.Skip(2).Take(2).ToArray());
    }
}
