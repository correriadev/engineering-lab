using System.Data;
using Microsoft.Data.SqlClient;

namespace Pix.Psp;

public sealed partial class PixStore
{
    public async Task<string?> GetPaymentTraceAsync(Guid paymentId, CancellationToken stop)
    {
        await using var connection = await OpenAsync(stop);
        using var command = new SqlCommand("SELECT TraceParent FROM dbo.Outbox WHERE PaymentId=@id", connection);
        command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = paymentId;
        return await command.ExecuteScalarAsync(stop) as string;
    }
}
