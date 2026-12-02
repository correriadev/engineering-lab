using System.Globalization;

namespace Pix.Lessons.Core.Policies;

public sealed record Request(string Id, string Destination, long Cents, bool Active = true);
public sealed record Issue(string PaymentId, string Field);
public sealed record Divergence(string Participant, DateOnly Date, string Id);

public static class Policies
{
    public static Func<Request, bool> AtMost(long limit) => payment => payment.Cents <= limit;
    public static Func<Request, bool> And(Func<Request, bool> left, Func<Request, bool> right)
        => payment => left(payment) && right(payment);
    public static Func<Request, bool> Eligible(long limit) => And(
        r => r.Active && !string.IsNullOrWhiteSpace(r.Destination),
        And(r => r.Cents > 0, AtMost(limit)));

    public static IReadOnlyList<Issue> Validate(IEnumerable<Request> rows)
    {
        List<Issue> found = [];
        foreach (var row in rows) Collect(row, found);
        return found;
    }
    public static void Collect(Request row, ICollection<Issue> issues)
    {
        if (row.Cents <= 0) issues.Add(new(row.Id, "amount"));
        if (string.IsNullOrWhiteSpace(row.Destination)) issues.Add(new(row.Id, "destination"));
        if (!row.Active) issues.Add(new(row.Id, "inactive"));
    }

    public static Func<T, V> Then<T, U, V>(this Func<T, U> first, Func<U, V> next)
        => input => next(first(input));

    public static Action RetryOnce(Action next) => () =>
    {
        try { next(); }
        catch (TimeoutException) { next(); }
    };
    public static Action Measure(Action next, Action onAttempt) => () => { onAttempt(); next(); };
}

public sealed class Check(Func<Request, bool> accepts, string error, Check? next = null)
{
    public string? Review(Request request) => accepts(request) ? next?.Review(request) : error;
}

public sealed record Divergences(IReadOnlyList<Divergence> Rows)
{
    public Divergences Filter(Func<Divergence, bool> predicate) => new(Rows.Where(predicate).ToArray());
}

public sealed class Wallet(long initial)
{
    public long Available { get; private set; } = initial;
    public long Held { get; private set; }
    public long Debited { get; private set; }
    public void Reserve(long cents)
    {
        if (cents <= 0 || cents > Available) throw new InvalidOperationException("Insufficient funds");
        Available -= cents;
        Held += cents;
    }
    public void Confirm(long cents) { ConsumeHold(cents); Debited += cents; }
    public void Release(long cents) { ConsumeHold(cents); Available += cents; }
    private void ConsumeHold(long cents)
    {
        if (cents <= 0 || cents > Held) throw new InvalidOperationException("Insufficient hold");
        Held -= cents;
    }
}

public sealed class Result<T>
{
    private readonly T? value;
    public string? Error { get; }
    private Result(T? value, string? error) { this.value = value; Error = error; }
    public static Result<T> Ok(T value) => new(value, null);
    public static Result<T> Fail(string reason) => new(default, reason);
    public Result<U> Bind<U>(Func<T, Result<U>> next) =>
        Error is null ? next(value!) : Result<U>.Fail(Error);
}

public interface INotice { void Send(string id); }
public sealed class NoNotice : INotice { public void Send(string id) { } }

public sealed record Decision(int PolicyVersion, bool Allowed);
public sealed class RuleBook(IReadOnlyDictionary<int, IReadOnlyList<Func<Request, bool>>> versions)
{
    public Decision Evaluate(int version, Request request) =>
        new(version, versions[version].All(rule => rule(request)));
}

public abstract record SettlementAnswer
{
    public abstract void Apply(Wallet wallet, long cents);
    public sealed record Confirmed : SettlementAnswer
    {
        public override void Apply(Wallet wallet, long cents) => wallet.Confirm(cents);
    }
    public sealed record Rejected : SettlementAnswer
    {
        public override void Apply(Wallet wallet, long cents) => wallet.Release(cents);
    }
    public sealed record Unknown : SettlementAnswer
    {
        public override void Apply(Wallet wallet, long cents) { } // Keep the reservation for reconciliation.
    }
}

public sealed class LimitService(Func<Request, bool> authorize)
{
    public bool MayReserve(Request request) => authorize(request);
}

public abstract class Importer
{
    protected abstract Request Parse(string line);
    public IReadOnlyList<Request> Import(IEnumerable<string> input)
    {
        var rows = input.Select(Parse).ToArray();
        if (Policies.Validate(rows).Count > 0) throw new FormatException("Invalid settlement batch");
        return rows;
    }
    protected static Request Split(string line, char sep)
    {
        var parts = line.Split(sep);
        return new(parts[0], parts[1], long.Parse(parts[2], CultureInfo.InvariantCulture));
    }
}
public sealed class CsvImporter : Importer { protected override Request Parse(string line) => Split(line, ','); }
public sealed class PipeImporter : Importer { protected override Request Parse(string line) => Split(line, '|'); }

public sealed class ReserveScript
{
    private readonly object gate = new();
    private readonly Dictionary<string, long> balance;
    private sealed record Payment(string Account, long Original, bool Settled = false, long Returned = 0);
    private readonly Dictionary<string, Payment> payments = [];
    private readonly HashSet<string> returns = [];
    public ReserveScript(string account, long cents) => balance = new() { [account] = cents };
    public bool Run(string account, string id, long cents)
    {
        lock (gate)
        {
            if (payments.ContainsKey(id) || cents <= 0 || balance[account] < cents) return false;
            payments.Add(id, new Payment(account, cents));
            balance[account] -= cents;
            return true;
        }
    }
    public void Settle(string id)
    {
        lock (gate) payments[id] = payments[id] with { Settled = true };
    }

    public bool Return(string id, string returnId, long cents)
    {
        lock (gate)
        {
            var payment = payments[id];
            if (!payment.Settled || cents <= 0 || cents > payment.Original - payment.Returned) return false;
            if (!returns.Add(returnId)) return false;
            payments[id] = payment with { Returned = payment.Returned + cents };
            balance[payment.Account] += cents;
            return true;
        }
    }
    public long Available(string account) { lock (gate) return balance[account]; }
}

// Minimal grammar: positive, <=integer, parentheses, &, |. The same AST is interpreted
// directly and compiled to a postfix instruction sequence to verify the virtual machine.
public abstract record Expr
{
    public abstract bool Evaluate(long cents);
    public abstract IEnumerable<Instruction> Compile();
    public sealed record Positive : Expr
    {
        public override bool Evaluate(long cents) => cents > 0;
        public override IEnumerable<Instruction> Compile() { yield return new("positive"); }
    }
    public sealed record AtMost(long Limit) : Expr
    {
        public override bool Evaluate(long cents) => cents <= Limit;
        public override IEnumerable<Instruction> Compile() { yield return new("atMost", Limit); }
    }
    public sealed record Binary(char Operator, Expr Left, Expr Right) : Expr
    {
        public override bool Evaluate(long cents) => Operator == '&'
            ? Left.Evaluate(cents) && Right.Evaluate(cents)
            : Left.Evaluate(cents) || Right.Evaluate(cents);
        public override IEnumerable<Instruction> Compile() =>
            Left.Compile().Concat(Right.Compile()).Append(new(Operator.ToString()));
    }
}

public readonly record struct Instruction(string Op, long Limit = 0);

public static class RuleLanguage
{
    public static Expr Parse(string source)
    {
        var parser = new Parser(source.Replace(" ", ""));
        var result = parser.Or();
        if (!parser.End) throw new FormatException("Unexpected trailing input");
        return result;
    }
    private sealed class Parser(string source)
    {
        private int position;
        public bool End => position == source.Length;
        private bool Take(string token)
        {
            if (!source.AsSpan(position).StartsWith(token, StringComparison.Ordinal)) return false;
            position += token.Length;
            return true;
        }
        public Expr Or()
        {
            var node = And();
            while (Take("|")) node = new Expr.Binary('|', node, And());
            return node;
        }
        private Expr And()
        {
            var node = Atom();
            while (Take("&")) node = new Expr.Binary('&', node, Atom());
            return node;
        }
        private Expr Atom()
        {
            if (Take("positive")) return new Expr.Positive();
            if (Take("("))
            {
                var inner = Or();
                if (!Take(")")) throw new FormatException("Missing closing parenthesis");
                return inner;
            }
            if (!Take("<=")) throw new FormatException("Expected comparison");
            var start = position;
            while (!End && char.IsAsciiDigit(source[position])) position++;
            return new Expr.AtMost(long.Parse(source.AsSpan(start, position - start), CultureInfo.InvariantCulture));
        }
    }
    public static bool Run(IEnumerable<Instruction> instructions, long cents)
    {
        var stack = new Stack<bool>();
        foreach (var instruction in instructions)
        {
            switch (instruction.Op)
            {
                case "positive": stack.Push(cents > 0); break;
                case "atMost": stack.Push(cents <= instruction.Limit); break;
                case "&": stack.Push(stack.Pop() & stack.Pop()); break;
                case "|": stack.Push(stack.Pop() | stack.Pop()); break;
                default: throw new FormatException($"Unknown opcode {instruction.Op}.");
            }
        }
        return stack.Count == 1 ? stack.Pop() : throw new FormatException("Invalid result stack");
    }
}
