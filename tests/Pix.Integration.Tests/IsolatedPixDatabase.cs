using Microsoft.Data.SqlClient;
using Pix.Psp;
using Xunit;

namespace Pix.Integration.Tests;

public sealed class IsolatedPixDatabase : IAsyncLifetime
{
    // Entire database belongs to this test class. Its outbox cannot be consumed by the running PSP stack.
    private readonly string name = $"PixTests_{Guid.NewGuid():N}";
    private string managementConnection = string.Empty;
    private bool created;
    public string ConnectionString { get; private set; } = string.Empty;
    public PixStore Store { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        var local = Environment.GetEnvironmentVariable("PIX_SQL_CONNECTION")
            ?? throw new InvalidOperationException("Set PIX_SQL_CONNECTION to a disposable SQL Server with CREATE DATABASE permission.");
        var builder = new SqlConnectionStringBuilder(local) { InitialCatalog = "master", Pooling = false };
        managementConnection = builder.ConnectionString;
        builder.InitialCatalog = name;
        ConnectionString = builder.ConnectionString;
        await ManagementAsync($"CREATE DATABASE [{name}]");
        created = true;
        try
        {
            Store = new PixStore(ConnectionString);
            await Store.InitializeAsync(CancellationToken.None);
        }
        catch
        {
            await DisposeAsync();
            throw;
        }
    }

    public async Task<string> SeedAsync(long cents = 10000)
    {
        var payer = $"it-{Guid.NewGuid():N}";
        await using var conn = new SqlConnection(ConnectionString);
        await conn.OpenAsync();
        await using var seed = new SqlCommand("INSERT dbo.Accounts(AccountId, AvailableCents) VALUES (@payer, @cents)", conn);
        seed.Parameters.AddWithValue("@payer", payer);
        seed.Parameters.AddWithValue("@cents", cents);
        await seed.ExecuteNonQueryAsync();
        return payer;
    }

    public async Task<long> CountAsync(string sql, Guid paymentId)
    {
        await using var conn = new SqlConnection(ConnectionString);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", paymentId);
        return Convert.ToInt64(await cmd.ExecuteScalarAsync());
    }

    private async Task ManagementAsync(string sql)
    {
        await using var conn = new SqlConnection(managementConnection);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DisposeAsync()
    {
        if (!created) return;
        await ManagementAsync($"ALTER DATABASE [{name}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{name}]");
        created = false;
    }
}
