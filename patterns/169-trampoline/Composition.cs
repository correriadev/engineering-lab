namespace InstantPayments.Lessons.Operations.Composition;

public abstract record Hop;
public sealed record Continue(Func<Hop> Next) : Hop;
public sealed record Finished(int Count) : Hop;
public static class References
{
    public static int Traverse(int start, IReadOnlyDictionary<int,int> links)
    {
        var visited = new HashSet<int>();
        Hop From(int current)
        {
            if (!visited.Add(current)) throw new InvalidDataException("cycle");
            return links.TryGetValue(current, out int next) ? new Continue(() => From(next)) : new Finished(visited.Count);
        }
        Hop step = From(start);
        while (step is Continue more) step = more.Next();
        return ((Finished)step).Count;
    }
}
