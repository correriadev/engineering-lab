using Microsoft.Data.Sqlite;
using Pix.Participant;

namespace Pix.Distribution.Tests;

public sealed class ParticipantPersistenceTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"pix-participant-{Guid.NewGuid():N}", "ledger.db");
    private readonly ParticipantStore _store;

    public ParticipantPersistenceTests()
    {
        _store = new ParticipantStore(_path);
        _store.Initialize();
    }

    [Fact]
    public void Lost_response_is_durable_and_a_replay_does_not_create_another_settlement()
    {
        var instruction = new Instruction("account-a", "destination", 8000);
        _store.SetRule("destination", new ReceiverRule("lose_response", true));

        var first = _store.Submit("e2e-p1", instruction);
        var reopened = new ParticipantStore(_path);
        var duplicate = reopened.Submit("e2e-p1", instruction);

        Assert.True(first.LostResponse);
        Assert.False(duplicate.LostResponse);
        Assert.True(reopened.Query("e2e-p1").Unavailable);
        Assert.Equal(8000, Assert.Single(reopened.Statement()).AmountCents);
        reopened.SetRule("destination", new ReceiverRule("normal"));
        Assert.Equal(first.Settlement, reopened.Query("e2e-p1").Settlement);
    }

    [Fact]
    public void Reusing_external_id_with_a_different_amount_conflicts_without_mutation()
    {
        var initial = new Instruction("source", "destination", 100);
        _store.Submit("ref", initial);
        Assert.True(_store.Submit("ref", initial with { AmountCents = 90 }).Conflict);
        Assert.Equal(100, Assert.Single(_store.Statement()).AmountCents);
    }

    [Fact]
    public async Task Concurrent_refunds_cannot_exceed_original_payment()
    {
        _store.Submit("orig", new Instruction("a", "b", 8000));
        using var gate = new ManualResetEventSlim(false);
        Task<Submission> Refund(string id, long amount) => Task.Run(() =>
        {
            gate.Wait();
            return _store.Submit(id, new Instruction("b", "a", amount, "orig"));
        });
        var first = Refund("ret1", 6000);
        var second = Refund("ret2", 4000);
        gate.Set();
        var refunds = await Task.WhenAll(first, second);
        Assert.Single(refunds, refund => refund.Settlement.Status == "settled");
        Assert.Single(refunds, refund => refund.Settlement.Status == "rejected");
        long totalReturned = _store.Statement().Where(s => s.OriginalEndToEndId == "orig").Sum(s => s.AmountCents);
        Assert.InRange(totalReturned, 4000, 6000);
        Assert.Equal("settled", _store.Query("orig").Settlement!.Status);
    }

    [Theory]
    [InlineData("a", "b", "original")]
    [InlineData("b", "a", "missing")]
    public void Invalid_refunds_are_a_stable_rejection_outside_the_financial_statement(
        string payer, string receiver, string original)
    {
        _store.Submit("original", new Instruction("a", "b", 3000));
        var rejected = _store.Submit("refund", new Instruction(payer, receiver, 1000, original));
        Assert.Equal("rejected", rejected.Settlement.Status);
        Assert.Single(_store.Statement());
    }

    public void Dispose()
    {
        using var db = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = _path }.ToString());
        SqliteConnection.ClearPool(db);
        Directory.Delete(Path.GetDirectoryName(_path)!, recursive: true);
    }
}
