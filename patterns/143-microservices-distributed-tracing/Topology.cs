using System.Diagnostics;

namespace InstantPayments.Lessons.Operations.Topology;
public static class InstantPaymentTrace
{
    public static Activity Consume(string parent)
    {
        var activity = new Activity("consume").SetIdFormat(ActivityIdFormat.W3C);
        activity.SetParentId(parent); return activity.Start();
    }
}
