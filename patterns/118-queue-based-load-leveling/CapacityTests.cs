using InstantPayments.Lessons.Operations.Capacity;
using Xunit.Abstractions;

namespace InstantPayments.Lessons.Operations.Tests;

public class CapacityTests(ITestOutputHelper output)
{

    [Fact, Trait("Pattern", "Queue-Based Load Leveling")]
    public void Restart_preserves_unacknowledged_receipt_jobs()
    {
        string dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        try {
            Guid[] jobs = [Guid.NewGuid(), Guid.NewGuid()];
            var first = new ReceiptSpool(dir);
            foreach (var job in jobs) first.Add(job);
            first.Ack(jobs[0]);
            Assert.Equal(new[] { jobs[1] }, new ReceiptSpool(dir).Pending());
            var volatileQueue = new Queue<Guid>(jobs);
            volatileQueue = new Queue<Guid>();
            Assert.Empty(volatileQueue);
        } finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }
}
