namespace InstantPayments.Lessons.Core.Initiation;

public interface IRouteFactory
{
    Func<string, bool> Validator { get; }
    Func<string, string> Encoder { get; }
}

public sealed class KeyRoute : IRouteFactory
{
    public Func<string, bool> Validator => value => value.Contains('@');
    public Func<string, string> Encoder => value => $"key:{value}";
}

public sealed class RouteKit
{
    private readonly Dictionary<string, Func<IRouteFactory>> registrations;
    public RouteKit(Dictionary<string, Func<IRouteFactory>> registrations, IEnumerable<string> required)
    {
        this.registrations = new(registrations);
        foreach (var mode in required)
            if (!this.registrations.ContainsKey(mode)) throw new ArgumentException($"Missing route {mode}");
    }
    public IRouteFactory Create(string mode) => registrations[mode]();
}

public sealed class Reservation(long opening)
{
    private long reserved;
    public long Reserved => reserved;
    public long Available => opening - reserved;
    public void Hold(long cents)
    {
        if (cents <= 0 || cents > Available) throw new ArgumentOutOfRangeException(nameof(cents));
        reserved += cents;
    }
}
