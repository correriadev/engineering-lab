namespace InstantPayments.Lessons.Operations.Closing;

public static class StatementPages
{
    // IDs are increasing and immutable; the watermark defines the visible window.
    public static IEnumerable<int[]> Read(List<int> ids, int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        int watermark = ids.DefaultIfEmpty().Max();
        int last = 0;
        while (true)
        {
            var page = ids.Where(id => id > last && id <= watermark).Order().Take(size).ToArray();
            if (page.Length == 0) yield break;
            last = page[^1];
            yield return page;
        }
    }
}
