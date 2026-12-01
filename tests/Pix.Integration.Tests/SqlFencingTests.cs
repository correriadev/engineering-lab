using System.Data;
using Microsoft.Data.SqlClient;
using Xunit;
using Xunit.Abstractions;

namespace Pix.Integration.Tests;

[Trait("Layer", "Integration")]
public sealed class SqlFencingTests(IsolatedPixDatabase db, ITestOutputHelper evidence)
    : IClassFixture<IsolatedPixDatabase>
{
    [Fact]
    public async Task Lider_obsoleto_nao_sobrescreve_o_checkpoint_mesmo_quando_volta_a_ser_o_dono()
    {
        await using var a = new SqlConnection(db.ConnectionString);
        await using var b = new SqlConnection(db.ConnectionString);
        await a.OpenAsync();
        await b.OpenAsync();
        Assert.NotEqual(a.ServerProcessId, b.ServerProcessId);
        await using (var setup = new SqlCommand("""
            CREATE TABLE dbo.FenceClock (Id int PRIMARY KEY, Tick bigint NOT NULL);
            INSERT dbo.FenceClock VALUES (1,10);
            CREATE TABLE dbo.FenceLease (
                ResourceId int PRIMARY KEY, Owner char(1) NULL, Epoch bigint NOT NULL, UntilTick bigint NOT NULL
            );
            INSERT dbo.FenceLease VALUES (1,NULL,0,0);
            CREATE TABLE dbo.FenceCheckpoint (
                ResourceId int PRIMARY KEY, ProtectedValue int NOT NULL, UnprotectedValue int NOT NULL
            );
            INSERT dbo.FenceCheckpoint VALUES (1,0,0);
            """, a))
            await setup.ExecuteNonQueryAsync();

        long first = Assert.IsType<long>(await Acquire(a, "A"));
        Assert.Null(await Acquire(b, "B"));
        Assert.True(await StoreCheckpoint(a, "A", first, 101));

        // A has paused after computing 102. The scheduler advances the authoritative test clock.
        await AdvanceClock(b, 20);
        long second = Assert.IsType<long>(await Acquire(b, "B"));
        Assert.True(second > first);
        Assert.True(await StoreCheckpoint(b, "B", second, 201));
        Assert.False(await StoreCheckpoint(a, "A", first, 102));
        await WriteWithoutFence(a, 102);
        Assert.Equal((201, 102), await ReadCheckpoint(b));

        // Reusing owner A distinguishes an epoch check from an owner-only comparison.
        await AdvanceClock(b, 30);
        long third = Assert.IsType<long>(await Acquire(a, "A"));
        Assert.True(third > second);
        Assert.False(await StoreCheckpoint(a, "A", first, 103));
        Assert.True(await StoreCheckpoint(a, "A", third, 301));
        Assert.Equal((301, 102), await ReadCheckpoint(b));
        evidence.WriteLine($"epochA={first}; epochB={second}; epochA2={third}; staleEpochRejected=true");
        evidence.WriteLine("Após takeover: valor protegido=201; valor sem fencing=102. Após reaquisição por A: protegido=301.");
    }

    private static async Task<long?> Acquire(SqlConnection connection, string owner)
    {
        // Expiration and epoch allocation happen at the protected store in one atomic statement.
        await using var cmd = new SqlCommand("""
            UPDATE l SET Owner=@owner, Epoch=Epoch+1, UntilTick=t.Tick+10
            OUTPUT INSERTED.Epoch
            FROM dbo.FenceLease l CROSS JOIN dbo.FenceClock t
            WHERE l.ResourceId=1 AND t.Id=1 AND l.UntilTick<=t.Tick;
            """, connection);
        cmd.Parameters.Add("@owner", SqlDbType.Char, 1).Value = owner;
        return (long?)await cmd.ExecuteScalarAsync();
    }

    private static async Task<bool> StoreCheckpoint(SqlConnection connection, string owner, long epoch, int value)
    {
        // The token is checked by SQL itself. Lock the lease until the guarded write commits.
        await using var cmd = new SqlCommand("""
            UPDATE s SET ProtectedValue=@value
            FROM dbo.FenceCheckpoint s
            JOIN dbo.FenceLease l WITH (UPDLOCK,HOLDLOCK) ON l.ResourceId=s.ResourceId
            CROSS JOIN dbo.FenceClock t
            WHERE s.ResourceId=1 AND t.Id=1 AND l.Owner=@owner AND l.Epoch=@epoch AND l.UntilTick>t.Tick;
            """, connection);
        cmd.Parameters.Add("@owner", SqlDbType.Char, 1).Value = owner;
        cmd.Parameters.Add("@epoch", SqlDbType.BigInt).Value = epoch;
        cmd.Parameters.Add("@value", SqlDbType.Int).Value = value;
        return await cmd.ExecuteNonQueryAsync() == 1;
    }

    private static async Task AdvanceClock(SqlConnection connection, long tick)
    {
        await using var cmd = new SqlCommand("UPDATE dbo.FenceClock SET Tick=@tick WHERE Id=1 AND Tick<@tick", connection);
        cmd.Parameters.Add("@tick", SqlDbType.BigInt).Value = tick;
        Assert.Equal(1, await cmd.ExecuteNonQueryAsync());
    }

    private static async Task WriteWithoutFence(SqlConnection connection, int value)
    {
        await using var cmd = new SqlCommand("UPDATE dbo.FenceCheckpoint SET UnprotectedValue=@value WHERE ResourceId=1", connection);
        cmd.Parameters.Add("@value", SqlDbType.Int).Value = value;
        Assert.Equal(1, await cmd.ExecuteNonQueryAsync());
    }

    private static async Task<(int, int)> ReadCheckpoint(SqlConnection connection)
    {
        await using var cmd = new SqlCommand("SELECT ProtectedValue,UnprotectedValue FROM dbo.FenceCheckpoint WHERE ResourceId=1", connection);
        await using var reader = await cmd.ExecuteReaderAsync();
        Assert.True(await reader.ReadAsync());
        return (reader.GetInt32(0), reader.GetInt32(1));
    }
}
