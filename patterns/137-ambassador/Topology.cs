using System.Net;

namespace InstantPayments.Lessons.Operations.Topology;

public sealed class AttemptBudget(int maximum)
{
    private int remaining = maximum;
    public bool TrySpend() => Interlocked.Decrement(ref remaining) >= 0;
}
public sealed class Ambassador(Func<HttpRequestMessage, HttpStatusCode> upstream)
{
    public HttpStatusCode Forward(string uri, AttemptBudget budget)
    {
        var status = HttpStatusCode.ServiceUnavailable;
        while (budget.TrySpend())
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, uri);
            status = upstream(request);
            if ((int)status < 500) break;
        }
        return status;
    }
}
