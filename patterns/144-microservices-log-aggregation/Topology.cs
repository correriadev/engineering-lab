namespace InstantPayments.Lessons.Operations.Topology;
public sealed record ServiceLog(string Payment, int Step, string Service, long Tick);
public static class TraceLogs
{
    public static ServiceLog[] ForPayment(IEnumerable<ServiceLog> logs, string payment) =>
        logs.Where(e => e.Payment == payment).OrderBy(e => e.Step).ToArray();
}
