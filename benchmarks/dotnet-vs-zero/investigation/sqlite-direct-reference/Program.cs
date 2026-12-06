using Microsoft.Data.Sqlite;

public static class Program
{
    public static void Main()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
    }
}
