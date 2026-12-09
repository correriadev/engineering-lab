using InstantPayments.Lessons.Core.Persistence;

namespace InstantPayments.Lessons.Core.Tests;

public sealed class SettlementTests
{

    private static void Persistent(Action<DaoFactory> test)
    {
        var dir = Directory.CreateTempSubdirectory("instant-payment-events-");
        try { test(new DaoFactory(Path.Combine(dir.FullName, "events.db"))); }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void PollingPublisherAdvancesDurableCursorWithEffect()
    {
        Persistent(factory =>
        {
            using (var db = factory.Open())
            {
                var reader = new PollingLedger(db);
                reader.Initialize();
                db.Execute("INSERT INTO feed VALUES(1,'P1',8000),(2,'P2',400),(3,'P3',50)");
                Assert.Equal(1, reader.Poll(1));
                Assert.Throws<IOException>(() => reader.Poll(1, () => throw new IOException("before checkpoint")));
            }
            using var recovered = factory.Open();
            var resumed = new PollingLedger(recovered);
            Assert.Equal(1, recovered.Scalar("SELECT position FROM cursor"));
            Assert.Equal(1, resumed.Poll(1));
            Assert.Equal(8400, recovered.Scalar("SELECT sum(cents) FROM debits"));

            // A consumer that acknowledges the third feed record before consolidating loses it after restart.
            recovered.Execute("UPDATE cursor SET position=3");
            Assert.Equal(0, resumed.Poll(1));
            Assert.Equal(0, recovered.Scalar("SELECT count(*) FROM debits WHERE id='P3'"));
        });
    }
}
