using System.Data;
using System.Net;
using Pix.Lessons.Operations.Composition;
using Xunit;

namespace Pix.Lessons.Operations.Tests;

public class CompositionTests
{
    private static Accounts Seed()
    {
        var accounts = new Accounts(); accounts.Seed("A", 10000); return accounts;
    }
    private sealed class Resource : IDisposable, IAsyncDisposable
    {
        public bool Released { get; private set; }
        public void Dispose() => Released = true;
        public ValueTask DisposeAsync() { Dispose(); return ValueTask.CompletedTask; }
    }
    private sealed class Handler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"status\":\"liquidado\",\"novidade\":true}") });
    }

    [Fact, Trait("Pattern", "Arrange/Act/Assert")]
    public void Isolate_duplicate_input_from_an_unrelated_network_failure()
    {
        var accounts = Seed();
        var service = new PaymentService(accounts);
        service.Initiate("p1", "A", 8000);
        service.Initiate("p1", "A", 8000);
        Assert.Equal(2000, accounts.For("A").Available);
        // Inject an earlier fault against a faulty handler. The final balance looks right
        // even though the test never reached the duplicate operation.
        var masked = Seed();
        void UnsafeHandle(bool transportAvailable)
        {
            if (!transportAvailable) throw new IOException("network before duplicate");
            masked.For("A").Reserve(8000);
        }
        UnsafeHandle(true);
        Assert.Throws<IOException>(() => UnsafeHandle(false));
        Assert.Equal(2000, masked.For("A").Available);
        Assert.Throws<InvalidOperationException>(() => UnsafeHandle(true));
    }

    [Fact, Trait("Pattern", "Clean Architecture")]
    public void Monetary_rule_has_no_http_or_persistence_parameter()
    {
        var method = typeof(Balance).GetMethod(nameof(Balance.Reserve))!;
        Assert.Equal(typeof(long), Assert.Single(method.GetParameters()).ParameterType);
        void CoupledRule(HttpRequestMessage request, Balance balance) =>
            balance.Reserve(long.Parse(request.Headers.GetValues("amount").Single()));
        using var transport = new HttpRequestMessage(); var account = new Balance(10000);
        Assert.Throws<InvalidOperationException>(() => CoupledRule(transport, account));
        account.Reserve(8000); Assert.Equal(2000, account.Available);
    }

    [Fact, Trait("Pattern", "Delegation")]
    public void Channels_delegate_key_normalization_to_one_type()
    {
        string[] inputs = [" PAY@EXAMPLE ", "Pay@Example"];
        Assert.Single(inputs.Select(x => new PixKey(x)).Distinct());
        string HttpAdapter(string input) => input.Trim().ToLowerInvariant();
        string WorkerAdapter(string input) => input.Trim();
        Assert.NotEqual(HttpAdapter(inputs[0]), WorkerAdapter(inputs[0]));
    }

    [Fact, Trait("Pattern", "Dependency Injection")]
    public void Clock_and_balance_source_are_configurable_for_replay()
    {
        var service = new ReserveFunds(Seed(), () => 7);
        Assert.Equal((2000L, 7L), service.For("A", 8000));
        var hardwired = new ReserveFunds(new Accounts(), () => DateTime.UtcNow.Ticks);
        Assert.Throws<KeyNotFoundException>(() => hardwired.For("A", 8000));
    }

    [Fact, Trait("Pattern", "Execute Around")]
    public void Scope_releases_reader_on_parse_error()
    {
        var resource = new Resource();
        Assert.Throws<FormatException>(() => ResourceScope.With<int>(() => resource, () => int.Parse("broken")));
        Assert.True(resource.Released);
        var manual = new Resource();
        Assert.Throws<FormatException>(() => { _ = int.Parse("broken"); manual.Dispose(); });
        Assert.False(manual.Released);
    }

    [Fact, Trait("Pattern", "Hexagonal Architecture")]
    public async Task Both_lookup_adapters_pass_the_same_status_contract()
    {
        using var http = new HttpClient(new Handler()) { BaseAddress = new("https://participant.test/") };
        IPartnerStatus[] adapters = [new MemoryPartner(new Dictionary<string,string>{{"p","liquidado"}}), new HttpPartner(http)];
        foreach (var adapter in adapters) Assert.Equal("liquidado", await adapter.Get("p"));
        var exactShapeConsumer = "{\"status\":\"liquidado\"}";
        Assert.NotEqual(exactShapeConsumer, await http.GetStringAsync("liquidacoes/p"));
    }

    [Fact, Trait("Pattern", "Layered Architecture")]
    public void Presentation_obtains_available_balance_via_read_only_service()
    {
        var store = Seed(); var page = new ReceiptPage(new StatementLayer(store));
        Assert.Equal("10000", page.Display("A"));
        void RenderThroughTable() => store.For("A").Reserve(100);
        RenderThroughTable(); Assert.Equal("9900", page.Display("A"));
    }

    [Fact, Trait("Pattern", "Marker Interface")]
    public void New_marked_message_still_requires_effect_deduplication()
    {
        var message = new Confirm(Guid.NewGuid()); var consumer = new Consumer(); int markOnly = 0;
        foreach (IRedrivable delivery in new[] { message, message }) {
            consumer.Receive(delivery);
            markOnly++; // Eligibility shortcut: execute every marked delivery.
        }
        Assert.Equal(1, consumer.Applied); Assert.Equal(2, markOnly);
    }

    [Fact, Trait("Pattern", "Monolithic Architecture")]
    public void Modules_in_one_host_share_an_authoritative_balance_through_its_owner()
    {
        var accounts = Seed(); var screen = new ReceiptPage(new StatementLayer(accounts));
        new PaymentService(accounts).Initiate("p", "A", 8000);
        Assert.Equal("2000", screen.Display("A"));
        // A module writing a shared table on its own bypasses the reservation invariant.
        var sharedTable = new Dictionary<string,long> { ["A"] = accounts.For("A").Available };
        void ForceReserve(string account,long amount) => sharedTable[account] -= amount;
        ForceReserve("A", 8000);
        Assert.Equal(-6000,sharedTable["A"]);
        Assert.Throws<InvalidOperationException>(() => accounts.For("A").Reserve(8000));
    }

    [Fact, Trait("Pattern", "Monostate")]
    public void Two_objects_with_static_fields_leak_configuration()
    {
        var a = new ParticipantOptions { Address = "A" }; var b = new ParticipantOptions { Address = "B" };
        Assert.NotEqual(a.Address, b.Address);
        var first = new SharedOptions { Address = "A" }; var second = new SharedOptions { Address = "B" };
        Assert.Equal(second.Address, first.Address);
    }

    [Fact, Trait("Pattern", "Multiton")]
    public void Clients_are_reused_per_participant_and_old_keys_evicted()
    {
        var clients = new PartnerClients(5); var first = clients.Get("a", 0);
        Assert.Same(first, clients.Get("a", 4)); Assert.NotSame(first, clients.Get("a", 5));
        for (int i = 6; i < 50; i++) clients.Get(i.ToString(), i);
        Assert.Equal(5, clients.Count);
        var eternal = Enumerable.Range(6,44).ToDictionary(i => i, i => new PartnerClients.Client(i.ToString()));
        Assert.Equal(44, eternal.Count);
    }

    [Fact, Trait("Pattern", "Mute Idiom")]
    public void Optional_delivery_failure_is_observable_and_financial_failure_propagates()
    {
        void Offline() => throw new IOException();
        Assert.False(OptionalNotice.Send(Offline)); Assert.Throws<IOException>(Offline);
        bool UnsafeCommit() { try { Offline(); } catch (IOException) { } return true; }
        Assert.True(UnsafeCommit());
    }

    [Fact, Trait("Pattern", "Object Mother")]
    public void Two_pending_fixtures_have_independent_balances()
    {
        var a = PaymentFixture.Pending(); var b = PaymentFixture.Pending();
        a.Account.Reserve(8000); Assert.Equal(10000, b.Account.Available);
        var shared = a; Assert.Equal(2000, shared.Account.Available);
        Assert.Equal("em_conciliacao", b.Status);
    }

    [Fact, Trait("Pattern", "Onion Architecture")]
    public void Reservation_runs_with_an_in_memory_adapter_and_domain_types()
    {
        var store = Seed(); var core = new ReserveFunds(store, () => 0);
        Assert.Equal(2000, core.For("A", 8000).Left);
        Assert.Equal(typeof(Balance), typeof(IBalances).GetMethod("For")!.ReturnType);
        Func<System.Data.DataRow,long> coupled = row => row.Field<long>("Disponivel");
        Assert.NotEqual(typeof(Balance), coupled.Method.GetParameters().Last().ParameterType);
    }

    [Fact, Trait("Pattern", "Resource Acquisition Is Initialization (RAII)")]
    public async Task Cancellation_disposes_the_owned_stream()
    {
        var lease = new Resource(); using var stop = new CancellationTokenSource(); stop.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            ResourceScope.Read(() => lease, token => Task.FromCanceled(token), stop.Token));
        Assert.True(lease.Released);
        var manual = new Resource();
        async Task Abandon() { await Task.FromCanceled(stop.Token); manual.Dispose(); }
        await Assert.ThrowsAnyAsync<OperationCanceledException>(Abandon); Assert.False(manual.Released);
    }

    [Fact, Trait("Pattern", "Servant")]
    public void One_masking_servant_formats_two_receipt_types_without_modifying_finances()
    {
        IReceiptIdentity[] receipts = [new OutgoingReceipt("123456"), new RefundReceipt("654321")];
        Assert.Equal(new[] { "***456", "***321" }, receipts.Select(ReceiptPrivacy.Mask));
        var balance = new Balance(8000);
        string UnsafeRender(IReceiptIdentity receipt) { balance.Reserve(1); return ReceiptPrivacy.Mask(receipt); }
        UnsafeRender(receipts[0]); Assert.Equal(7999, balance.Available);
    }

    [Fact, Trait("Pattern", "Service Layer")]
    public void Initiation_enforces_immutable_intent_and_lookup_has_no_money_effect()
    {
        var accounts = Seed(); var api = new PaymentService(accounts); api.Initiate("k","A",8000);
        Assert.Throws<InvalidOperationException>(() => api.Initiate("k","A",50));
        var query = new StatementLayer(accounts); Assert.Equal(2000, query.Available("A"));
        long UnsafeQuery() { accounts.For("A").Reserve(50); return query.Available("A"); }
        Assert.Equal(1950, UnsafeQuery());
    }

    [Fact, Trait("Pattern", "Service Locator")]
    public void Missing_runtime_registration_surfaces_during_resolution()
    {
        var locator = new Locator();
        Assert.Throws<KeyNotFoundException>(() => locator.Resolve<IBalances>());
        var accounts = Seed(); locator.Register<IBalances>(accounts);
        Assert.Same(accounts, locator.Resolve<IBalances>());
        Assert.Equal(2000, new ReserveFunds(accounts, () => 0).For("A",8000).Left);
    }

    [Fact, Trait("Pattern", "Singleton")]
    public void Shared_codebook_is_immutable_but_process_dedup_disappears_on_restart()
    {
        Assert.Same(StatusCatalog.Instance, StatusCatalog.Instance); Assert.Equal("rejeitado", StatusCatalog.Instance.Decode(1));
        var firstHost = new HashSet<string>(); Assert.True(firstHost.Add("p")); Assert.False(firstHost.Add("p"));
        var restarted = new HashSet<string>(); Assert.True(restarted.Add("p"));
    }

    [Fact, Trait("Pattern", "Subclass Sandbox")]
    public void Simulated_partner_can_emit_outcomes_without_access_to_psp_ledger()
    {
        var account = new Balance(10000); var partner = new ThresholdBehavior(8000);
        partner.Process(8000); partner.Process(8001); Assert.Equal(new[] { "liquidado","rejeitado" },partner.Responses);
        Assert.Equal(10000,account.Available);
        void LeakyBehavior(Balance remote) => remote.Reserve(8000);
        LeakyBehavior(account); Assert.Equal(2000,account.Available);
    }

    [Fact, Trait("Pattern", "Trampoline")]
    public void Long_reference_chain_finishes_with_constant_call_stack_and_detects_cycle()
    {
        var links = Enumerable.Range(0, 20000).ToDictionary(i => i, i => i+1);
        Assert.Equal(20001, References.Traverse(0, links));
        links.Add(20000, 0);
        Assert.Throws<InvalidDataException>(() => References.Traverse(0, links));
        // Bound the counterexample so a cycle cannot crash the runner.
        int Unsafe(int at, int budget) => budget == 0 ? at : Unsafe(links[at], budget-1);
        Assert.NotEqual(20000, Unsafe(0, 128));
    }

    [Fact, Trait("Pattern", "Twin")]
    public void Reader_and_exporter_share_one_source_of_receipt_status()
    {
        string current = "aceito"; var reader = new ReceiptReader(_ => current);
        var exporter = new ReceiptExporter(reader); var disconnected = new ReceiptExporter(new(_ => "aceito"));
        current = "liquidado"; Assert.Equal("p,liquidado", exporter.Export("p"));
        Assert.Equal("p,aceito",disconnected.Export("p"));
    }
}
