namespace InstantPayments.Lessons.Operations.Portal;

public sealed class Routes
{
    private readonly Dictionary<string, Func<string,string>> pages = new();
    public void Register(string path, Func<string,string> handler) => pages.Add(path,handler);
    public (int Code, string Body) Dispatch(string path, string id) =>
        pages.TryGetValue(path,out var handler) ? (200,handler(id)) : (404,"not-found");
}
