namespace InstantPayments.Lessons.Core.Policies;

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
