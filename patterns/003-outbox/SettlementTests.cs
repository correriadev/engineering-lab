using InstantPayments.Lessons.Core.Persistence;

namespace InstantPayments.Lessons.Core.Tests;

public sealed class SettlementTests
{
    private static readonly Entry Row = new("P1", "B", 8000, 1);

    private static void Persistent(Action<DaoFactory> test)
    {
        var dir = Directory.CreateTempSubdirectory("instant-payment-events-");
        try { test(new DaoFactory(Path.Combine(dir.FullName, "events.db"))); }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void TransactionalOutboxRetainsMessageAfterProducerRestart()
    {
        Persistent(factory =>
        {
            using (var writer = factory.Open()) factory.For(writer).SaveHold(Row);
            using var relay = factory.Open(); // Separate connection/process lifetime; broker not part of this exercise.
            Assert.Equal("P1", Assert.Single(relay.Read("SELECT id FROM outbox", r => r.GetString(0))));
            new PaymentDao(relay).Add(Row with { Id = "P2" });
            Assert.Equal(1, relay.Scalar("SELECT count(*) FROM payments LEFT JOIN outbox USING(id) WHERE outbox.id IS NULL"));
        });
    }
}
