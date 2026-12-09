namespace InstantPayments.Lessons.Operations.Concurrency;
public static class AsyncStatus
{
    public static async Task<string> Query(Func<CancellationToken, Task<string>> api, CancellationToken token) =>
        await api(token);
    public static Task<string> FromCallback(Action<Action<string>, Action<Exception>, Action> subscribe)
    {
        var result = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        subscribe(status => result.TrySetResult(status), error => result.TrySetException(error),
            () => result.TrySetCanceled());
        return result.Task;
    }
}
