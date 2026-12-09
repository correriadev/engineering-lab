using System.Globalization;

namespace InstantPayments.Lessons.Core.Policies;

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
