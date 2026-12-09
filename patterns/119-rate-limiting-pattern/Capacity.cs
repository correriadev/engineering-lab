namespace InstantPayments.Lessons.Operations.Capacity;

public sealed class PerClientWindow(int limit, long width)
{
    private readonly object gate = new();
    private readonly Dictionary<string, (long Window, int Count)> windows = [];
    public bool Allow(string client, long tick)
    {
        lock (gate)
        {
            var window = tick / width;
            var previous = windows.GetValueOrDefault(client);
            int used = previous.Window == window ? previous.Count : 0;
            if (used >= limit) return false;
            windows[client] = (window, used + 1);
            return true;
        }
    }
}
