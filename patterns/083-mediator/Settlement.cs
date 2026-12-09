namespace InstantPayments.Lessons.Core.Settlement;

public sealed class InstantPaymentMediator(Func<string, long, bool> reserve, Func<string, long> available)
{
    public bool Handle(Reserve command) => reserve(command.Account, command.Cents);
    public long Handle(Balance query) => available(query.Account);
}
public sealed record Reserve(string Account, long Cents);
public sealed record Balance(string Account);
