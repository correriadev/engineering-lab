using Pix.Lessons.Operations.Closing;
using Xunit;

namespace Pix.Lessons.Operations.Tests;

public class ClosingTests
{
    private static Movement[] Example() =>
        [new Credit(1, "A", 8000), new Credit(2, "A", 8000), new Refund(3, "A", 2000), new Credit(1, "A", 8000)];

    private sealed class RefundAudit : IAudit<Refund>
    {
        public List<int> Audited { get; } = [];
        public void Inspect(Refund m) => Audited.Add(m.Id);
    }

    [Fact, Trait("Pattern", "Acyclic Visitor")]
    public void Refund_audit_only_accepts_its_optional_movement_interface()
    {
        var audit = new RefundAudit();
        Assert.False(Example()[0].TryAudit(audit));
        Assert.True(Example()[2].TryAudit(audit));
        Assert.Equal(new[] { 3 }, audit.Audited);
        Assert.False(typeof(IMovementVisitor).IsAssignableFrom(typeof(RefundAudit)));
        Assert.Contains(typeof(IMovementVisitor).GetMethods(), m => m.GetParameters()[0].ParameterType == typeof(Credit));
    }

    [Fact, Trait("Pattern", "Collection Pipeline")]
    public void Distinct_identity_preserves_independent_equal_amounts()
    {
        var rows = Example();
        Assert.Equal(14000, ClosingLedger.ByAccount(rows)["A"]);
        Assert.Equal(6000, rows.DistinctBy(m => m.Amount).Sum(m => m.Accept(new Net())));
    }

    [Fact, Trait("Pattern", "Composite")]
    public void Nested_batch_cannot_charge_same_payment_twice()
    {
        var leaf = new Batch(new Item(Example()[0]));
        var report = new Batch(leaf, new Batch(leaf, new Item(Example()[2])));
        Assert.Equal(6000, report.Close());
        Assert.Equal(14000, report.Items().Sum(m => m.Accept(new Net())));
    }

    [Fact, Trait("Pattern", "Data Locality")]
    public void Contiguous_and_linked_scans_must_consume_identical_inputs()
    {
        var amounts = Enumerable.Range(1, 100000).Select(i => (long)i).ToArray();
        Locality.Node? chain = null;
        foreach (var amount in amounts) chain = new(amount, chain);
        Assert.Equal(5000050000L, Locality.Sum(amounts));
        Assert.Equal(Locality.Sum(amounts), Locality.Sum(chain));
        Assert.NotEqual(Locality.Sum(chain), Locality.Sum(amounts[..^1]));
    }

    [Fact, Trait("Pattern", "Dirty Flag")]
    public void Refund_invalidates_a_previously_materialized_total()
    {
        var statement = new Statement();
        statement.Apply(Example()[0]);
        var raw = new List<Movement> { Example()[0] };
        long? unsafeCache = null;
        long UnsafeRead() => unsafeCache ??= ClosingLedger.ByAccount(raw).Values.Sum();
        Assert.Equal(8000, statement.Total); Assert.Equal(8000,UnsafeRead());
        statement.Apply(Example()[2]); raw.Add(Example()[2]);
        Assert.Equal(6000, statement.Total);
        Assert.Equal(8000, UnsafeRead());
    }

    [Fact, Trait("Pattern", "Double Buffer")]
    public void Concurrent_reader_sees_previous_snapshot_while_next_is_built()
    {
        var dashboard = new Dashboard();
        dashboard.Refresh(Example()[..1], () => { });
        Snapshot? observed = null;
        dashboard.Refresh(Example()[..2], () => observed = dashboard.Read());
        Assert.Equal(new Snapshot(1, 8000), observed);
        Assert.Equal(new Snapshot(2, 16000), dashboard.Read());
        // One field at a time: a reader interleaved between the two assignments sees a torn close.
        var unsafeFields = (count: 1, net: 8000L);
        unsafeFields.count = 2;
        var betweenWrites = unsafeFields;
        unsafeFields.net = 16000;
        Assert.Equal((2, 8000L), betweenWrites);
    }

    [Fact, Trait("Pattern", "Double Dispatch")]
    public void Movement_and_analysis_types_change_the_computed_value()
    {
        Movement refund = Example()[2];
        Assert.Equal(-2000, refund.Accept(new Net()));
        Assert.Equal(2000, refund.Accept(new GrossVolume()));
        static long GenericAmount(Movement value) => value.Amount;
        Assert.NotEqual(refund.Accept(new Net()), GenericAmount(refund));
    }

    [Fact, Trait("Pattern", "Flyweight")]
    public void Amount_is_extrinsic_while_immutable_institution_is_shared()
    {
        var pool = new Institutions();
        var debit = pool.Entry("PSP", 8000);
        var refund = pool.Entry("PSP", 2000);
        Assert.Same(debit.Institution, refund.Institution);
        Assert.Equal(8000, debit.Cents);
        Assert.Equal(2000, refund.Cents);
        var entriesByInstitution = new Dictionary<string, Entry> { ["PSP"] = debit };
        Assert.NotEqual(refund.Cents, entriesByInstitution["PSP"].Cents);
    }

    [Fact, Trait("Pattern", "Game Loop")]
    public void Three_virtual_ticks_do_not_depend_on_wall_time()
    {
        var clock = new SettlementClock();
        var settled = false;
        var wall = DateTimeOffset.UnixEpoch;
        var due = wall.AddMinutes(1);
        clock.After(3, () => settled = true);
        clock.Step(); clock.Step();
        Assert.False(settled);
        clock.Step();
        Assert.True(settled);
        bool WallClockFixture(DateTimeOffset instant) => instant >= due;
        Assert.False(WallClockFixture(wall)); Assert.True(WallClockFixture(wall.AddMinutes(1)));
    }

    [Fact, Trait("Pattern", "Iterator")]
    public void Watermark_and_cursor_preserve_page_membership_after_insert()
    {
        List<int> ids = [2, 3, 4];
        using var it = StatementPages.Read(ids, 2).GetEnumerator();
        Assert.True(it.MoveNext());
        Assert.Equal(new[] { 2, 3 }, it.Current);
        ids.Insert(0, 1); ids.Add(5);
        Assert.True(it.MoveNext());
        Assert.Equal(new[] { 4 }, it.Current);
        Assert.False(it.MoveNext());
        Assert.Equal(new[] { 3, 4 }, ids.Skip(2).Take(2).ToArray());
    }

    [Fact, Trait("Pattern", "MapReduce")]
    public void Cross_partition_retries_count_as_one_payment()
    {
        var rows = Example();
        Assert.Equal(14000, ClosingLedger.ParallelNet(rows, 3));
        Assert.Equal(22000, rows.Chunk(2).Sum(chunk => ClosingLedger.ByAccount(chunk).Values.Sum()));
    }

    [Fact, Trait("Pattern", "Pipeline")]
    public void Malformed_last_row_cannot_publish_an_incomplete_close()
    {
        var published = new List<long>();
        string[] rows = ["8000", "-2000", "invalid"];
        Assert.Throws<FormatException>(() => ClosingLedger.Import(rows, published.Add));
        Assert.Empty(published);
        long running = 0;
        Assert.Throws<FormatException>(() =>
        {
            foreach (var row in rows) published.Add(running += long.Parse(row));
        });
        Assert.Equal(new long[] { 8000, 6000 }, published);
    }

    [Fact, Trait("Pattern", "Spatial Partition")]
    public void Near_point_in_adjacent_cell_is_included()
    {
        Point[] points = [new("west", 1, 1), new("east", 10, 1)];
        var map = new SupportMap(points, 10);
        Assert.Equal("east", Assert.Single(map.Within(9, 1, 2)).Name);
        Assert.DoesNotContain(points, p => p.X / 10 == 9 / 10 && Math.Abs(p.X - 9) <= 2);
    }

    [Fact, Trait("Pattern", "Update Method")]
    public void Reordering_entities_preserves_due_payments()
    {
        SimPayment[] entities = [new(1, 3, false), new(2, 1, false)];
        static int[] Due(IEnumerable<SimPayment> items) => items.Select(p => p.Update(1))
            .Where(p => p.Settled).Select(p => p.Id).ToArray();
        Assert.Equal(new[] { 2 }, Due(entities));
        Assert.Equal(Due(entities), Due(entities.Reverse()));
        static int[] PositionBased(IEnumerable<SimPayment> items, int elapsed) =>
            items.Select((p,index) => (p,index)).Where(x => x.index < elapsed).Select(x => x.p.Id).ToArray();
        Assert.Equal(new[] { 1 }, PositionBased(entities,1));
        Assert.Equal(new[] { 2 }, PositionBased(entities.Reverse(),1));
    }

    [Fact, Trait("Pattern", "Visitor")]
    public void Financial_audit_accounts_for_every_movement_type()
    {
        var events = Example()[..3];
        Assert.Equal(14000, events.Sum(m => m.Accept(new Net())));
        Assert.Equal(16000, events.OfType<Credit>().Sum(c => c.Amount));
    }
}
