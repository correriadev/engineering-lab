using Pix.Lessons.Core.Initiation;

namespace Pix.Lessons.Core.Tests;

public class InitiationTests
{
    private static readonly Transfer Sample = new(new(new("a")), new(new("b")), new(8000));

    [Fact]
    public void AbstractDocumentReadsOlderReceipt()
    {
        var old = new ReceiptDocument(new(8000), new Dictionary<string, object>());
        var next = new ReceiptDocument(old.Amount, new Dictionary<string, object> { ["channel"] = "app" });
        Assert.Null(old.Optional<string>("channel"));
        Assert.Equal("app", next.Optional<string>("channel"));
        var untyped = new Dictionary<string, object> { ["amount"] = "8000" };
        Assert.Throws<InvalidCastException>(() => (long)untyped["amount"]);
    }

    [Fact]
    public void AbstractFactoryKeepsValidatorAndEncoderCompatible()
    {
        var key = new KeyRoute();
        Assert.Equal("key:a@lab", Routes.Submit(key, "a@lab"));
        Assert.Throws<FormatException>(() => Routes.Submit(new AccountRoute(), "a@lab"));
        var mixed = key.Validator("a@lab") ? new AccountRoute().Encoder("a@lab") : null;
        Assert.Equal("account:a@lab", mixed);
    }

    [Fact]
    public void BridgeAddsFormatAcrossTwoChannels()
    {
        List<string> app = [], email = [];
        foreach (var channel in new[] { app, email })
            new ReceiptDelivery(new AuditFormat(), channel.Add).Deliver(Sample);
        Assert.Equal("A>B:8000", Assert.Single(app));
        Assert.Equal(app, email);
        Assert.Throws<NotSupportedException>(() => CoupledDelivery("email", "audit", Sample));
    }

    private sealed class AuditFormat : IReceiptFormat
    {
        public string Format(Transfer p) => $"{p.From.Account.Value}>{p.To.Account.Value}:{p.Amount.Cents}";
    }
    private static string CoupledDelivery(string channel, string format, Transfer p) =>
        (channel, format) switch
        {
            ("app", "audit") => new AuditFormat().Format(p),
            ("app", "compact") or ("email", "compact") => new CompactFormat().Format(p),
            _ => throw new NotSupportedException()
        };

    [Fact]
    public void BuilderKeepsFirstPaymentIndependent()
    {
        var builder = new ReceiptBuilder(Sample).Add("first");
        var original = builder.Build();
        builder.Add("second").Build();
        Assert.Equal("first", Assert.Single(original.Notes));
        var shared = new SharedNotesBuilder(Sample);
        shared.Add("first");
        var leaked = shared.Build();
        shared.Add("second");
        Assert.Equal(2, leaked.Notes.Count);
    }

    [Fact]
    public void ComponentCanAdvanceClockWithoutSending()
    {
        var now = DateTimeOffset.UnixEpoch;
        List<Money> sent = [];
        List<DateTimeOffset> records = [];
        var sim = new PaymentSimulator(() => now, sent.Add, records.Add);
        now = now.AddSeconds(10);
        Assert.Equal(now, sim.Now);
        Assert.Empty(sent);
        sim.Submit(Sample.Amount);
        Assert.Equal(now, Assert.Single(records));
        void CoupledTick() { now = now.AddSeconds(10); sim.Submit(Sample.Amount); }
        CoupledTick();
        Assert.Equal(2, sent.Count);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(8099)]
    public void ConverterPreservesCentavos(long cents)
    {
        var reais = new Money(cents).Reais;
        Assert.Equal(cents, Money.FromReais(reais).Cents);
        Assert.NotEqual(cents, decimal.Truncate(reais / 100m * 100m));
    }

    private class UntypedFixture { public UntypedFixture Amount(long cents) => this; }
    private sealed class AccountFixture : UntypedFixture { }
    [Fact]
    public void CrtpPreservesSpecificBuilderType()
    {
        KeyFixture configured = new KeyFixture().WithAmount(new(123)).ToKey("a@lab");
        Assert.Equal(123, configured.Amount.Cents);
        Assert.Equal("a@lab", configured.Key);
        var loose = new UntypedFixture().Amount(123);
        Assert.Throws<InvalidCastException>(() => (AccountFixture)loose);
    }

    private sealed class Lookup : IReceiptLookup { public string Get(string id) => $"receipt:{id}"; }
    private sealed class UnsupportedLookup : IReceiptLookup { public string Get(string id) => throw new NotSupportedException(); }
    [Fact]
    public void ExtensionObjectsAdvertiseOptionalLookup()
    {
        var simple = new Extensions();
        var extended = new Extensions();
        extended.Register<IReceiptLookup>(new Lookup());
        Assert.Null(simple.Find<IReceiptLookup>());
        Assert.Equal("receipt:P1", extended.Find<IReceiptLookup>()!.Get("P1"));
        Assert.Throws<NotSupportedException>(() => new UnsupportedLookup().Get("P1"));
    }

    [Fact]
    public void FactoryRefusesUnrecognizedMode()
    {
        Assert.Equal("account:123", Routes.Submit(Routes.Create("account"), "123"));
        Assert.Throws<ArgumentException>(() => Routes.Create("invented"));
        static IRouteFactory DefaultAccount(string mode) => mode == "key" ? new KeyRoute() : new AccountRoute();
        Assert.Equal("account:123", Routes.Submit(DefaultAccount("invented"), "123"));
    }

    [Fact]
    public void FactoryKitDetectsMissingRouteBeforeReserving()
    {
        var modes = new Dictionary<string, Func<IRouteFactory>> { ["key"] = () => new KeyRoute() };
        Assert.Throws<ArgumentException>(() => new RouteKit(modes, ["key", "account"]));
        var account = new Reservation(10000);
        account.Hold(8000);
        Assert.Throws<KeyNotFoundException>(() => modes["account"]());
        Assert.Equal(2000, account.Available);
    }

    [Fact]
    public void FactoryMethodLetsIssuerChooseFormat()
    {
        ReceiptIssuer[] issuers = [new CompactIssuer(), new AuditIssuer()];
        Assert.Equal(new[] { "B;8000", "A>B:8000" }, issuers.Select(i => i.Issue(Sample)));
        Assert.Throws<NotSupportedException>(() => CoupledDelivery("email", "audit", Sample));
    }
    private sealed class AuditIssuer : ReceiptIssuer
    {
        protected override IReceiptFormat CreateFormat() => new AuditFormat();
    }

    [Fact]
    public void FluentInterfaceRejectsMissingAmount()
    {
        var draft = new FluentPayment().From(Sample.From).To(Sample.To);
        Assert.Throws<InvalidOperationException>(() => draft.Build());
        Assert.Equal(Sample, draft.Pay(new(8000)).Build());
        static Transfer DefaultAmount(Payer p, Recipient r, Money money = default) => new(p, r, money);
        Assert.Equal(0, DefaultAmount(Sample.From, Sample.To).Amount.Cents);
    }

    [Fact]
    public void ImmutableSnapshotKeepsPriorAmount()
    {
        var updated = Sample with { Amount = new(300) };
        Assert.Equal(8000, Sample.Amount.Cents);
        Assert.Equal(300, updated.Amount.Cents);
        var live = new MutableAmount { Cents = 8000 };
        var reader = live;
        live.Cents = 300;
        Assert.Equal(300, reader.Cents);
    }
    private sealed class MutableAmount { public long Cents { get; set; } }

    [Fact]
    public void MoneyAccumulatesExactCents()
    {
        var total = new Money(0);
        double approximation = 0;
        for (int i = 0; i < 10; i++)
        {
            total += Money.FromReais(0.01m);
            approximation += 0.01;
        }
        Assert.Equal(0.10m, total.Reais);
        Assert.NotEqual(0.10, approximation);
        Assert.Throws<ArgumentOutOfRangeException>(() => Money.FromReais(0.001m));
    }

    [Fact]
    public void ParameterObjectKeepsTheRolesDistinct()
    {
        var intent = new Transfer(Amount: new(8000), To: Sample.To, From: Sample.From);
        Assert.Equal("A", intent.From.Account.Value);
        static string LegacyDebit(string payer, string recipient, string cents) => $"{payer}:{cents}";
        Assert.Equal("B:8000", LegacyDebit(Sample.To.Account.Value, Sample.From.Account.Value, "8000"));
        Assert.Contains("CS1503", ConsumerCompiler.Errors(
            "new Transfer(new Recipient(new(\"A\")), new Recipient(new(\"B\")), new Money(8000))"));
    }

    [Fact]
    public void PrivateClassDataProtectsReservation()
    {
        var hold = new Reservation(100);
        hold.Hold(80);
        Assert.Throws<ArgumentOutOfRangeException>(() => hold.Hold(21));
        Assert.Equal(20, hold.Available);
        var exposed = new MutableAmount { Cents = 80 };
        exposed.Cents = -80;
        Assert.True(100 - exposed.Cents > 100);
    }

    [Fact]
    public void PropertyTracksKeyAndExtensionType()
    {
        var properties = new ReceiptProperties();
        var channel = new PropertyKey<string>("channel");
        properties.Set(channel, "app");
        Assert.Equal("app", properties.Get(channel));
        Assert.Throws<KeyNotFoundException>(() => properties.Get(new PropertyKey<string>("chanel")));
        Assert.Throws<FormatException>(() => properties.Get(new PropertyKey<long>("channel")));
        var open = new Dictionary<string, object> { ["cents"] = true };
        Assert.Throws<InvalidCastException>(() => (long)open["cents"]);
    }

    [Fact]
    public void PrototypeCopiesMutableNotes()
    {
        var old = new Draft("B", ["original"]);
        var next = old.CopyTo("C");
        next.Notes.Add("next");
        Assert.Single(old.Notes);
        var shallow = old with { Destination = "C" };
        shallow.Notes.Clear();
        Assert.Empty(old.Notes);
    }

    [Fact]
    public void RoleObjectPreservesParticipantIdentity()
    {
        var bank = new Participant("PSP1");
        Assert.Same(bank.AsPayer().Participant, bank.AsReceiver().Participant);
        var secondRegistration = new Participant(Guid.NewGuid().ToString());
        Assert.NotEqual(bank.Id, secondRegistration.AsReceiver().Participant.Id);
    }

    [Fact]
    public void StepBuilderOnlyExposesTheNextStage()
    {
        Assert.Equal(Sample, Steps.From(Sample.From).To(Sample.To).Pay(Sample.Amount));
        // Public return types determine what an incomplete consumer can call.
        Assert.Empty(ConsumerCompiler.Errors("Steps.From(new(new(\"A\"))).To(new(new(\"B\"))).Pay(new(8000))"));
        Assert.Contains("CS1061", ConsumerCompiler.Errors("Steps.From(new(new(\"A\"))).Pay(new(8000))"));
        var incomplete = new UnsafeDraft { Amount = Sample.Amount };
        Assert.Null(incomplete.Build().Destination);
    }
    private sealed class UnsafeDraft
    {
        public string? Destination { get; set; }
        public Money Amount { get; set; }
        public (string? Destination, Money Amount) Build() => (Destination, Amount);
    }

    [Fact]
    public void TypeObjectAddsChannelWithItsOwnLimit()
    {
        var channels = new ChannelCatalog([new("app", 9000), new("kiosk", 2000)]);
        Assert.True(channels["app"].Accepts(Sample.Amount));
        Assert.False(channels["kiosk"].Accepts(Sample.Amount));
        static long AmbiguousLimit(bool app, bool kiosk) => app ? 9000 : kiosk ? 2000 : 0;
        Assert.True(AmbiguousLimit(true, true) >= Sample.Amount.Cents);
    }

    [Fact]
    public void ValueObjectNormalizesAccountIdentity()
    {
        Assert.Single(new HashSet<AccountRef> { new(" account-a "), new("ACCOUNT-A") });
        Assert.Equal(2, new HashSet<ReferenceAccount> { new("ACCOUNT-A"), new("ACCOUNT-A") }.Count);
    }
    private sealed class ReferenceAccount(string id) { public string Id { get; } = id; }
}
