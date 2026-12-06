using System;
using System.Runtime.InteropServices;

public static class Program
{
    [DllImport("sqlite3")] private static unsafe extern int sqlite3_open(byte* name, out nint db);
    [DllImport("sqlite3")] private static unsafe extern int sqlite3_exec(nint db, byte* sql, nint callback, nint arg, nint error);
    [DllImport("sqlite3")] private static unsafe extern int sqlite3_prepare_v2(nint db, byte* sql, int length, out nint statement, nint tail);
    [DllImport("sqlite3")] private static unsafe extern int sqlite3_step(nint statement);
    [DllImport("sqlite3")] private static unsafe extern long sqlite3_column_int64(nint statement, int column);
    [DllImport("sqlite3")] private static unsafe extern int sqlite3_finalize(nint statement);
    [DllImport("sqlite3")] private static unsafe extern int sqlite3_close(nint db);

    public static int Main()
    {
        unsafe
        {
            nint db;
            fixed (byte* name = ":memory:"u8)
            {
                if (sqlite3_open(name, out db) != 0)
                {
                    if (db != 0) sqlite3_close(db);
                    return 1;
                }
            }

            fixed (byte* sql = "CREATE TABLE settlements(id TEXT PRIMARY KEY, amount INTEGER NOT NULL);INSERT OR IGNORE INTO settlements VALUES('test-1',8000);INSERT OR IGNORE INTO settlements VALUES('test-1',8000);"u8)
            {
                if (sqlite3_exec(db, sql, 0, 0, 0) != 0)
                {
                    sqlite3_close(db);
                    return 2;
                }
            }

            nint statement;
            fixed (byte* sql = "SELECT COUNT(*), SUM(amount) FROM settlements;"u8)
            {
                if (sqlite3_prepare_v2(db, sql, -1, out statement, 0) != 0)
                {
                    sqlite3_close(db);
                    return 3;
                }
            }
            if (sqlite3_step(statement) != 100)
            {
                sqlite3_finalize(statement);
                sqlite3_close(db);
                return 4;
            }
            long rows = sqlite3_column_int64(statement, 0);
            long total = sqlite3_column_int64(statement, 1);
            int finalized = sqlite3_finalize(statement);
            int closed = sqlite3_close(db);
            Console.Write("rows="); Console.Write(rows);
            Console.Write(" total="); Console.WriteLine(total);
            return rows == 1 && total == 8000 && finalized == 0 && closed == 0 ? 0 : 5;
        }
    }
}
