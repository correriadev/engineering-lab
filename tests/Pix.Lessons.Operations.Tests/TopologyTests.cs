using System.Diagnostics;
using System.Net;
using Pix.Lessons.Operations.Topology;
using Xunit;

namespace Pix.Lessons.Operations.Tests;

public class TopologyTests
{
    [Fact, Trait("Pattern", "Ambassador")]
    public void Client_and_egress_proxy_share_attempt_budget()
    {
        int deliveries = 0;
        var proxy = new Ambassador(_ => { deliveries++; return HttpStatusCode.ServiceUnavailable; });
        var budget = new AttemptBudget(2);
        for (int retry = 0; retry < 3; retry++) proxy.Forward("https://partner.test", budget);
        Assert.Equal(2, deliveries);
        deliveries = 0;
        for (int retry = 0; retry < 3; retry++) proxy.Forward("https://partner.test", new(2));
        Assert.Equal(6, deliveries);
    }

    [Fact, Trait("Pattern", "Caching")]
    public void Cached_read_expires_and_cannot_authorize_a_second_payment()
    {
        long now = 0, ledger = 10000;
        var cache = new ReceiptCache<long>(5, () => now);
        Assert.Equal(10000, cache.Read("A", () => ledger));
        ledger -= 8000;
        Assert.True(cache.Read("A", () => ledger) >= 8000);
        Assert.False(ledger >= 8000);
        now = 5;
        Assert.Equal(2000, cache.Read("A", () => ledger));
    }

    [Fact, Trait("Pattern", "Feature Toggle")]
    public void Pin_assignment_for_a_payment_across_percentage_changes()
    {
        string id = "P1"; var pinned = new Dictionary<string, bool>();
        bool Route(string payment, int percent) =>
            pinned.TryGetValue(payment, out var old) ? old : pinned[payment] = Rollout.ForPayment(payment, percent);
        Assert.False(Route(id, 0)); Assert.False(Route(id, 100)); Assert.True(Route("P2", 100));
        Assert.NotEqual(Rollout.ForPayment(id, 0), Rollout.ForPayment(id, 100));
    }

    [Fact, Trait("Pattern", "Health Check")]
    public void Outbox_can_accept_writes_during_an_isolated_broker_outage()
    {
        var health = new OutboxHealth(true, true, false);
        Assert.True(health.Alive); Assert.True(health.ReadyToAccept); Assert.False(health.ReadyToDeliver);
        var restartOnAnyFailure = !health.BrokerReachable || !health.DatabaseWritable;
        Assert.True(restartOnAnyFailure);
    }

    [Fact, Trait("Pattern", "Leader Election")]
    public void Former_leader_cannot_overwrite_the_new_cursor()
    {
        var cluster = new Coordinator();
        long first = cluster.Acquire("old", 0, 5)!.Value;
        Assert.Null(cluster.Acquire("new", 4, 5));
        long second = cluster.Acquire("new", 5, 5)!.Value;
        Assert.True(cluster.Write(second, 6, 42)); Assert.False(cluster.Write(first, 6, 4)); Assert.Equal(42, cluster.Cursor);
        int unfenced = 42;
        void Save(int next) => unfenced = next;
        Save(4); Assert.Equal(4, unfenced);
    }

    [Fact, Trait("Pattern", "Microservices API Gateway")]
    public async Task Gateway_preserves_identity_when_routing_an_initiation()
    {
        const string body = """{"pagador":"A","recebedor":"B","valorCentavos":8000}""";
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://local.test/pix?lang=pt")
        {
            Content = new StringContent(body,System.Text.Encoding.UTF8,"application/json")
        };
        request.Headers.Add("X-Client-Id", "payer");
        request.Headers.Add("Idempotency-Key", "p1"); request.Headers.Add("X-Correlation-Id", "c1");
        using var forwarded = await PixGateway.ForwardAsync(request, new("https://upstream.test"));
        Assert.Equal(body,await forwarded.Content!.ReadAsStringAsync());
        Assert.Equal("application/json",forwarded.Content.Headers.ContentType!.MediaType);
        Assert.Equal("payer",forwarded.Headers.GetValues("X-Client-Id").Single());
        Assert.Equal("?lang=pt",forwarded.RequestUri!.Query);
        Assert.Equal("/payments", forwarded.RequestUri!.AbsolutePath);
        Assert.Equal("p1", forwarded.Headers.GetValues("Idempotency-Key").Single());
        Assert.Equal("c1", forwarded.Headers.GetValues("X-Correlation-Id").Single());
        using var regenerated = new HttpRequestMessage(HttpMethod.Post, forwarded.RequestUri);
        regenerated.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
        Assert.NotEqual("p1", regenerated.Headers.GetValues("Idempotency-Key").Single());
    }

    [Fact, Trait("Pattern", "Microservices Distributed Tracing")]
    public void Two_broker_deliveries_link_back_to_the_publication()
    {
        string parent;
        using (var activity = new Activity("publish").SetIdFormat(ActivityIdFormat.W3C).Start()) parent = activity.Id!;
        using (var first = PixTrace.Consume(parent))
        using (var retry = PixTrace.Consume(parent))
        {
            Assert.Equal(first.TraceId, retry.TraceId); Assert.Equal(first.ParentSpanId, retry.ParentSpanId);
            Assert.NotEqual(first.SpanId, retry.SpanId);
        }
        using var orphan = new Activity("consume").SetParentId(ActivityTraceId.CreateRandom(), ActivitySpanId.CreateRandom()).Start();
        Assert.DoesNotContain(orphan.TraceId.ToString(), parent);
    }

    [Fact, Trait("Pattern", "Microservices Log Aggregation")]
    public void Concurrent_payments_with_identical_times_have_separate_histories()
    {
        ServiceLog[] logs = [new("p2", 2, "worker", 7), new("p1", 2, "worker", 7), new("p1", 1, "api", 7)];
        Assert.Equal(new[] { "api", "worker" }, TraceLogs.ForPayment(logs, "p1").Select(e => e.Service));
        Assert.Equal(3, logs.Count(e => e.Tick == 7));
    }

    [Fact, Trait("Pattern", "Microservices Pattern - Self-Registration")]
    public void Only_workers_that_renewed_their_lease_remain_discoverable()
    {
        var directory = new WorkerDirectory(); directory.Heartbeat("a", 4); directory.Heartbeat("b", 5);
        directory.Heartbeat("b", 10);
        Assert.Equal(new[] { "b" }, directory.Active(5));
        var neverExpires = new HashSet<string>();
        void Register(string node) => neverExpires.Add(node);
        Register("a"); Register("b"); Register("b");
        Assert.Contains("a", neverExpires.Except(directory.Active(5)));
    }

    [Fact, Trait("Pattern", "Registry")]
    public void Adapter_collision_and_missing_key_are_observable()
    {
        var adapters = new Adapters<string>(); adapters.Register("psp", "a");
        Assert.Throws<ArgumentException>(() => adapters.Register("psp", "b"));
        Assert.Throws<KeyNotFoundException>(() => adapters.Resolve("typo"));
        Assert.Equal("a", adapters.Resolve("psp"));
        var overwrite = new Dictionary<string, string> { ["psp"] = "a" }; overwrite["psp"] = "b";
        Assert.NotEqual(adapters.Resolve("psp"), overwrite["psp"]);
    }

    [Fact, Trait("Pattern", "Sharding")]
    public void Repeated_amounts_spread_across_account_partitions()
    {
        var db = new PartitionedStatements(4);
        for (int account = 0; account < 20; account++) db.Write(account, 8000);
        Assert.Equal(4, db.PartitionCount); Assert.Equal(160000, db.Total);
        Assert.Single(Enumerable.Repeat(8000, 20).GroupBy(amount => amount % 4));
    }

    [Fact, Trait("Pattern", "Strangler")]
    public void Shadow_reads_detect_disagreement_without_replaying_money_movement()
    {
        int oldBalance = 2000, projected = 1800;
        var router = new StranglerReads(_ => oldBalance, _ => projected);
        Assert.Equal((2000L, false), router.Shadow("a"));
        int writes = 0;
        void Debit() { oldBalance -= 100; writes++; }
        Debit(); Debit();
        Assert.Equal(1800, oldBalance); Assert.Equal(2, writes);
    }
}
