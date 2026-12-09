namespace InstantPayments.Lessons.Operations.Portal;
public sealed record Draft(string PaymentId, long Amount);
public sealed class DraftSessions
{
    private readonly Dictionary<string, Draft> drafts = [];
    private readonly HashSet<string> intents = [];
    public void Save(string session, Draft draft) => drafts[session] = draft;
    public bool Submit(string session) => intents.Add(drafts[session].PaymentId);
    public int Count => intents.Count;
}
