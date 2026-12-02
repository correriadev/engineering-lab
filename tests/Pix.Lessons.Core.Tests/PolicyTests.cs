using Pix.Lessons.Core.Policies;
using Policy = Pix.Lessons.Core.Policies.Policies;

namespace Pix.Lessons.Core.Tests;

public class PolicyTests
{
    private static readonly Request Pix = new("P1", "B", 8000);

    [Fact]
    public void BytecodeRejectsUnknownOpcode()
    {
        var expr = RuleLanguage.Parse("positive & <=8000");
        foreach (var amount in new long[] { 0, 1, 7999, 8000, 8001 })
            Assert.Equal(expr.Evaluate(amount), RuleLanguage.Run(expr.Compile(), amount));
        var invalid = new Instruction("omitted-check");
        Assert.Throws<FormatException>(() => RuleLanguage.Run([invalid], 100000));
        // A permissive interpreter treats every instruction outside its table as true.
        static bool Permissive(Instruction op, long cents) => op.Op != "atMost" || cents <= op.Limit;
        Assert.True(Permissive(invalid, 100000));
    }

    [Fact]
    public void ChainOfResponsibilityMustVisitTheLimitCheck()
    {
        var limit = new Check(Policy.AtMost(8000), "limit");
        var balance = new Check(Policy.AtMost(10000), "funds", limit);
        var first = new Check(r => r.Cents > 0, "amount", balance);
        Assert.Null(first.Review(Pix));
        Assert.Equal("limit", first.Review(Pix with { Cents = 8001 }));
        Assert.Null(new Check(Policy.AtMost(10000), "funds").Review(Pix with { Cents = 8001 }));
    }

    [Fact]
    public void CollectingParameterKeepsPaymentId()
    {
        Request[] rows = [Pix with { Cents = 0 }, new("P2", "", 0)];
        var issues = Policy.Validate(rows);
        Assert.Equal(new Issue[] { new("P1", "amount"), new("P2", "amount"), new("P2", "destination") }, issues);
        Assert.Single(issues.Where(i => i.Field == "amount").Select(i => i.Field).Distinct());
    }

    [Fact]
    public void CombinatorPreservesAllRequiredPredicates()
    {
        var allowed = Policy.Eligible(8000);
        foreach (var active in new[] { false, true })
            foreach (var cents in new long[] { 0, 1, 8001 })
                foreach (var dest in new[] { "", "B" })
                    Assert.Equal(active && cents == 1 && dest == "B", allowed(new("P", dest, cents, active)));
        static bool Leaky(Request r) => (r.Active && r.Cents > 0) || r.Destination.Length > 0;
        var inactive = Pix with { Active = false };
        Assert.True(Leaky(inactive));
        Assert.False(allowed(inactive));
    }

    [Fact]
    public void CurryingKeepsProfileLimitStable()
    {
        var daytime = Policy.AtMost(10000);
        var overnight = Policy.AtMost(2000);
        Assert.True(daytime(Pix));
        Assert.False(overnight(Pix));
        var mutableLimit = 10000L;
        bool BoundToShared(Request r) => r.Cents <= mutableLimit;
        mutableLimit = 2000;
        Assert.False(BoundToShared(Pix));
    }

    [Fact]
    public void DecoratorCountsPhysicalAttempts()
    {
        static int Count(bool perAttempt)
        {
            int attempts = 0, observations = 0;
            void Unstable() { if (++attempts == 1) throw new TimeoutException(); }
            void Observe() => observations++;
            var operation = perAttempt ? Policy.RetryOnce(Policy.Measure(Unstable, Observe))
                                       : Policy.Measure(Policy.RetryOnce(Unstable), Observe);
            operation();
            return observations;
        }
        Assert.Equal(2, Count(true));
        Assert.Equal(1, Count(false));
    }

    [Fact]
    public void DomainModelProtectsReservationsFromDoubleRelease()
    {
        var wallet = new Wallet(10000);
        wallet.Reserve(8000);
        wallet.Confirm(6000);
        wallet.Release(2000);
        Assert.Throws<InvalidOperationException>(() => wallet.Release(2000));
        Assert.Equal((4000L, 0L, 6000L), (wallet.Available, wallet.Held, wallet.Debited));
        var open = new Dictionary<string, long> { ["available"] = 4000, ["debited"] = 6000 };
        open["available"] += 2000;
        Assert.Equal(12000, open.Values.Sum());
    }

    [Fact]
    public void FiltererPreservesBaseSetForIndependentQueries()
    {
        var day = new DateOnly(2026, 1, 1);
        Divergence[] source = [new("A", day, "1"), new("B", day.AddDays(1), "2")];
        var original = new Divergences(source);
        Assert.Single(original.Filter(d => d.Participant == "A").Rows);
        Assert.Single(original.Filter(d => d.Date > day).Rows);
        var shared = source.ToList();
        shared.RemoveAll(d => d.Participant != "A");
        Assert.DoesNotContain(shared, d => d.Date > day);
    }

    [Fact]
    public void FunctionCompositionDoesNotChangeTheMonetaryUnit()
    {
        Func<string, string> normalize = raw => raw.Trim();
        var parse = normalize.Then<string, string, long>(long.Parse).Then(n => new Request("P", "B", n));
        Assert.Equal(8000, parse(" 8000 ").Cents);
        Assert.Throws<FormatException>(() => parse(" "));
        var wrong = normalize.Then(raw => long.Parse(raw) / 100);
        Assert.Equal(80, wrong(" 8000 "));
    }

    [Fact]
    public void InterpreterRespectsGrouping()
    {
        const long amount = 8000;
        Assert.True(RuleLanguage.Parse("positive | <=9000 & <=10").Evaluate(amount));
        Assert.False(RuleLanguage.Parse("(positive | <=9000) & <=10").Evaluate(amount));
        static bool LeftToRight(long n) => (n > 0 || n <= 9000) && n <= 10;
        Assert.False(LeftToRight(amount));
    }

    [Fact]
    public void MonadPreservesFirstFailureAndSkipsTheDebit()
    {
        var calls = 0;
        Result<string> Debit(string id) { calls++; return Result<string>.Ok(id); }
        var failed = Result<string>.Fail("unresolved destination");
        Assert.Equal("unresolved destination", failed.Bind(Debit).Error);
        Assert.Equal(0, calls);
        var directory = new Dictionary<string, string>();
        var credited = new List<string>();
        string LegacyResolve(string key) => directory.GetValueOrDefault(key, "default-account");
        credited.Add(LegacyResolve("absent-key"));
        Assert.Equal("default-account", Assert.Single(credited));
    }

    [Fact]
    public void NotificationReportsAllProblemsBeforeApplyingEffects()
    {
        var input = new Request("P1", "", 8000, Active: false);
        var wallet = new Wallet(10000);
        var errors = Policy.Validate([input]);
        if (errors.Count == 0) wallet.Reserve(input.Cents);
        Assert.Equal(10000, wallet.Available);
        Assert.Equal(new[] { "destination", "inactive" }, errors.Select(e => e.Field));

        Issue? ReserveBeforeValidation(Request r)
        {
            wallet.Reserve(r.Cents);
            return Policy.Validate([r]).FirstOrDefault();
        }
        Assert.Equal("destination", ReserveBeforeValidation(input)?.Field);
        Assert.Equal(2000, wallet.Available);
    }

    [Fact]
    public void NullObjectIsSafeForOptionalNoticeOnly()
    {
        var wallet = new Wallet(10000);
        wallet.Reserve(8000);
        INotice notices = new NoNotice();
        notices.Send("P1");
        Assert.Equal(8000, wallet.Held);
        SettlementAnswer bogusFallback = new SettlementAnswer.Confirmed();
        bogusFallback.Apply(wallet, 8000);
        Assert.Equal(8000, wallet.Debited);
    }

    [Fact]
    public void RuleEngineCanExplainPriorVersion()
    {
        var book = new RuleBook(new Dictionary<int, IReadOnlyList<Func<Request, bool>>>
        {
            [1] = [Policy.AtMost(10000)],
            [2] = [Policy.AtMost(5000)]
        });
        var decision = book.Evaluate(1, Pix);
        Assert.Equal(decision, book.Evaluate(decision.PolicyVersion, Pix));
        Assert.False(book.Evaluate(2, Pix).Allowed);
        Assert.True(decision.Allowed);
    }

    [Fact]
    public void SpecialCaseLeavesUncertainOutcomeReserved()
    {
        var wallet = new Wallet(10000);
        wallet.Reserve(8000);
        new SettlementAnswer.Unknown().Apply(wallet, 8000);
        Assert.Equal(2000, wallet.Available);
        SettlementAnswer? response = null;
        (response ?? new SettlementAnswer.Rejected()).Apply(wallet, 8000);
        Assert.Equal(10000, wallet.Available);
    }

    [Theory]
    [InlineData(7999, true)]
    [InlineData(8000, true)]
    [InlineData(8001, false)]
    public void SpecificationKeepsApiAndWorkerAligned(long cents, bool expected)
    {
        var request = Pix with { Cents = cents };
        Assert.Equal(expected, Policy.Eligible(8000)(request));
        if (cents == 8000) Assert.NotEqual(expected, request.Cents < 8000);
    }

    [Fact]
    public void StrategyReplacesWholeAuthorizationPolicy()
    {
        var businessDay = new LimitService(Policy.AtMost(10000));
        var holiday = new LimitService(Policy.AtMost(2000));
        Assert.True(businessDay.MayReserve(Pix));
        Assert.False(holiday.MayReserve(Pix));
        // The older mobile handler recognizes only "night". The portal gained the new holiday policy.
        static bool Mobile(string profile, Request r) => r.Cents <= (profile == "night" ? 2000 : 10000);
        static bool Portal(string profile, Request r) => r.Cents <= (profile is "night" or "holiday" ? 2000 : 10000);
        Assert.True(Mobile("holiday", Pix));
        Assert.False(Portal("holiday", Pix));
    }

    [Fact]
    public void TemplateMethodValidatesEveryImportFormat()
    {
        Assert.Equal(new CsvImporter().Import(["P,B,8"]), new PipeImporter().Import(["P|B|8"]));
        Assert.Throws<FormatException>(() => new PipeImporter().Import(["P||0"]));
        static Request UncheckedImport(string line)
        {
            var fields = line.Split('|');
            return new(fields[0], fields[1], long.Parse(fields[2]));
        }
        Assert.Equal(0, UncheckedImport("P||0").Cents);
    }

    [Fact]
    public void TransactionScriptCannotReserveTwiceAgainstTheSameFunds()
    {
        var script = new ReserveScript("A", 10000);
        Assert.True(script.Run("A", "P1", 8000));
        Assert.False(script.Run("A", "P2", 3000));
        Assert.Equal(2000, script.Available("A"));
        Assert.False(script.Return("P1", "D1", 6000));
        script.Settle("P1");
        Assert.True(script.Return("P1", "D1", 6000));
        Assert.False(script.Return("P1", "D2", 4000));
        Assert.False(script.Return("P1", "D1", 1000));
        Assert.Equal(8000, script.Available("A"));

        var returned = new List<long>();
        bool LegacyReturn(long cents)
        {
            // A separate script copied only the original-value check and forgot earlier returns.
            if (cents <= 0 || cents > 8000) return false;
            returned.Add(cents);
            return true;
        }
        Assert.True(LegacyReturn(6000));
        Assert.True(LegacyReturn(4000));
        Assert.Equal(10000, returned.Sum());
    }
}
