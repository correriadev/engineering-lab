namespace InstantPayments.Lessons.Operations.Closing;

public sealed record Point(string Name, int X, int Y);
public sealed class SupportMap(IEnumerable<Point> points, int cellSize)
{
    private int Cell(int x) => (int)Math.Floor((double)x / cellSize);
    private readonly Point[] all = points.ToArray();
    public IEnumerable<Point> Within(int x, int y, int radius)
    {
        var cells = all.ToLookup(p => (Cell(p.X), Cell(p.Y)));
        for (var a = Cell(x - radius); a <= Cell(x + radius); a++)
            for (var b = Cell(y - radius); b <= Cell(y + radius); b++)
                foreach (var p in cells[(a, b)])
                    if (Math.Pow(x - p.X, 2) + Math.Pow(y - p.Y, 2) <= Math.Pow(radius, 2))
                        yield return p;
    }
}
