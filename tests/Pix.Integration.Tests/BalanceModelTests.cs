using Pix.Domain;
using Xunit;
using Xunit.Abstractions;

namespace Pix.Integration.Tests;

[Trait("Layer", "Integration")]
public sealed class BalanceModelTests(IsolatedPixDatabase db, ITestOutputHelper evidence)
    : IClassFixture<IsolatedPixDatabase>
{
    [Theory]
    [InlineData(2201)]
    [InlineData(7039)]
    [InlineData(9901)]
    public async Task Balance_and_ledger_match_model_after_interleaved_deliveries(int seed)
    {
        var random = new Random(seed);
        const long opening = 10000;
        var payer = await db.SeedAsync(opening);
        var transfers = new List<(Guid Id, long Cents, string Result)>();
        var model = new Dictionary<Guid, string>();
        for (int i = 0; i < 8; i++)
        {
            long cents = random.Next(1, 900);
            var request = new PaymentRequest(payer, $"receiver-{i}", cents);
            var first = await db.Store.CreatePaymentAsync(payer, $"intent-{i}", request, default);
            var repeat = await db.Store.CreatePaymentAsync(payer, $"intent-{i}", request, default);
            Assert.Equal(first.PaymentId, repeat.PaymentId);
            transfers.Add((first.PaymentId, cents, i % 2 == 0 ? "settled" : "rejected"));
            model.Add(first.PaymentId, "reserved");
        }

        // Multiple delivery IDs may represent the same external outcome; the same ID may be retried.
        var observations = new List<(Guid Payment, Guid Event, string Result)>();
        foreach (var transfer in transfers)
        {
            var terminal = Guid.NewGuid();
            observations.Add((transfer.Id, terminal, transfer.Result));
            observations.Add((transfer.Id, terminal, transfer.Result));
            observations.Add((transfer.Id, Guid.NewGuid(), transfer.Result));
            observations.Add((transfer.Id, Guid.NewGuid(), "reconciling"));
        }
        var shuffled = observations.ToArray();
        random.Shuffle(shuffled);
        foreach (var step in shuffled)
        {
            await db.Store.ApplyResultAsync(step.Event, step.Payment, step.Result, default);
            if (step.Result is "settled" or "rejected")
                model[step.Payment] = step.Result;
            var expectedReserved = transfers.Where(x => model[x.Id] == "reserved").Sum(x => x.Cents);
            var expectedDebited = transfers.Where(x => model[x.Id] == "settled").Sum(x => x.Cents);
            var account = Assert.IsType<Pix.Psp.Account>(await db.Store.GetAccountAsync(payer, default));
            Assert.Equal(expectedReserved, account.ReservedCents);
            Assert.Equal(expectedDebited, account.DebitedCents);
            Assert.Equal(opening - expectedReserved - expectedDebited, account.AvailableCents);
        }
        evidence.WriteLine($"seed={seed}, payments={transfers.Count}, deliveries={observations.Count}, opening balance={opening}; model checked after each delivery.");
    }
}
