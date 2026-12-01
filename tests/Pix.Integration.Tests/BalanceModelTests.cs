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
    public async Task Saldo_e_razao_correspondem_ao_modelo_apos_entregas_intercaladas(int seed)
    {
        var random = new Random(seed);
        const long opening = 10000;
        var payer = await db.SeedAsync(opening);
        var transfers = new List<(Guid Id, long Cents, string Result)>();
        var model = new Dictionary<Guid, string>();
        for (int i = 0; i < 8; i++)
        {
            long cents = random.Next(1, 900);
            var request = new PaymentRequest(payer, $"recebedor-{i}", cents);
            var first = await db.Store.CreatePaymentAsync(payer, $"intent-{i}", request, default);
            var repeat = await db.Store.CreatePaymentAsync(payer, $"intent-{i}", request, default);
            Assert.Equal(first.PaymentId, repeat.PaymentId);
            transfers.Add((first.PaymentId, cents, i % 2 == 0 ? "liquidado" : "rejeitado"));
            model.Add(first.PaymentId, "reservado");
        }

        // Multiple delivery IDs may represent the same external outcome; the same ID may be retried.
        var observations = new List<(Guid Payment, Guid Event, string Result)>();
        foreach (var transfer in transfers)
        {
            var terminal = Guid.NewGuid();
            observations.Add((transfer.Id, terminal, transfer.Result));
            observations.Add((transfer.Id, terminal, transfer.Result));
            observations.Add((transfer.Id, Guid.NewGuid(), transfer.Result));
            observations.Add((transfer.Id, Guid.NewGuid(), "em_conciliacao"));
        }
        var shuffled = observations.ToArray();
        random.Shuffle(shuffled);
        foreach (var step in shuffled)
        {
            await db.Store.ApplyResultAsync(step.Event, step.Payment, step.Result, default);
            if (step.Result is "liquidado" or "rejeitado")
                model[step.Payment] = step.Result;
            var expectedReserved = transfers.Where(x => model[x.Id] == "reservado").Sum(x => x.Cents);
            var expectedDebited = transfers.Where(x => model[x.Id] == "liquidado").Sum(x => x.Cents);
            var account = Assert.IsType<Pix.Psp.Account>(await db.Store.GetAccountAsync(payer, default));
            Assert.Equal(expectedReserved, account.ReservadoCentavos);
            Assert.Equal(expectedDebited, account.DebitadoCentavos);
            Assert.Equal(opening - expectedReserved - expectedDebited, account.DisponivelCentavos);
        }
        evidence.WriteLine($"seed={seed}, pagamentos={transfers.Count}, entregas={observations.Count}, saldo inicial={opening}; modelo conferido após cada entrega.");
    }
}
