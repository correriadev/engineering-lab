using InstantPayments.Lessons.Operations.Capacity;
using Xunit.Abstractions;
using System.Text.Json;

namespace InstantPayments.Lessons.Operations.Tests;

public class CapacityTests(ITestOutputHelper output)
{

    [Fact, Trait("Pattern", "Bulkhead")]
    public async Task Exports_cannot_take_payment_capacity()
    {
        var shared = await ProbeCapacity(isolated: false);
        var separated = await ProbeCapacity(isolated: true);

        // The slow handlers are held by a gate, so this property does not depend on timing.
        Assert.Equal(0, shared.PaymentsDuringCongestion.Completed);
        Assert.True(shared.PaymentsDuringCongestion.Backlog > 0);
        Assert.True(shared.PaymentsDuringCongestion.Rejected > 0);
        Assert.True(separated.PaymentsDuringCongestion.Completed > 0);
        Assert.Equal(2, shared.ExportsDuringCongestion.Running);
        Assert.Equal(1, separated.ExportsDuringCongestion.Running);

        foreach (var result in new[] { shared, separated })
        {
            Assert.Equal(5, result.ExportsAfterDrain.Received);
            Assert.Equal(8, result.PaymentsAfterDrain.Received);
            foreach (var snapshot in new[] { result.ExportsAfterDrain, result.PaymentsAfterDrain })
            {
                Assert.Equal(snapshot.Received, snapshot.Accepted + snapshot.Rejected);
                Assert.Equal(snapshot.Accepted, snapshot.Completed);
                Assert.Equal(0, snapshot.Failed);
                Assert.Equal(0, snapshot.Pending);
                Assert.Equal(0, snapshot.Backlog);
                Assert.NotNull(snapshot.QueueP95Milliseconds);
                Assert.NotNull(snapshot.EndToEndP95Milliseconds);
            }
            output.WriteLine(JsonSerializer.Serialize(result));
        }
    }

    private sealed record Profile(string ResourceLayout, LoadSnapshot ExportsDuringCongestion,
        LoadSnapshot PaymentsDuringCongestion, LoadSnapshot ExportsAfterDrain, LoadSnapshot PaymentsAfterDrain);

    private static async Task<Profile> ProbeCapacity(bool isolated)
    {
        var holdExports = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var saturated = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        int active = 0;
        int expectedActive = isolated ? 1 : 2;
        async Task Export()
        {
            if (Interlocked.Increment(ref active) == expectedActive) saturated.TrySetResult();
            await holdExports.Task;
            Interlocked.Decrement(ref active);
        }

        await using var server = new BulkheadLoad(isolated, Export, () => Task.CompletedTask);
        var calls = new List<Task<bool>> { server.ExportAsync(), server.ExportAsync() };
        // Timeout bounds a broken fixture; elapsed time is not the acceptance criterion.
        var timeout = TimeSpan.FromSeconds(10);
        try
        {
            await saturated.Task.WaitAsync(timeout);
            for (int i = 0; i < 3; i++) calls.Add(server.ExportAsync());
            var reads = Enumerable.Range(0, 8).Select(_ => server.ReadPaymentAsync()).ToArray();
            calls.AddRange(reads);
            if (isolated) Assert.True(await reads[0].WaitAsync(timeout));

            var congestedExports = server.Snapshot(Workload.Export);
            var congestedPayments = server.Snapshot(Workload.Payment);
            holdExports.TrySetResult();
            await Task.WhenAll(calls).WaitAsync(timeout);
            return new(isolated ? "isolado" : "compartilhado", congestedExports, congestedPayments,
                server.Snapshot(Workload.Export), server.Snapshot(Workload.Payment));
        }
        finally
        {
            holdExports.TrySetResult();
        }
    }
}
