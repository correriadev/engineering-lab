using System.Diagnostics;

namespace Pix.Lessons.Operations.Topology;
public static class PixTrace
{
    public static Activity Consume(string parent)
    {
        var activity = new Activity("consume").SetIdFormat(ActivityIdFormat.W3C);
        activity.SetParentId(parent); return activity.Start();
    }
}
