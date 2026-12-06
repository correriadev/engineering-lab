using System;
using System.Runtime.InteropServices;
using Pix.Domain;

public static class Program
{
    [DllImport("PixRuleNative", EntryPoint = "pix_require_positive", CallingConvention = CallingConvention.Cdecl)]
    private static extern int RequirePositive(long cents);

    public static int Main()
    {
        long[] cases = [long.MinValue, -1, 0, 1, 8000, long.MaxValue];
        int failures = 0;
        foreach (long cents in cases)
        {
            string expected = "ok";
            try { PixRules.RequirePositive(cents); }
            catch (PixRuleException error) { expected = error.Code; }
            int result = RequirePositive(cents);
            string actual = result == 0 ? "ok" : result == 1 ? "invalid_amount" : "unknown_error";
            bool same = expected == actual;
            Console.WriteLine($"cents={cents} dotnet={expected} zero={actual} match={same}");
            if (!same) failures++;
        }
        Console.WriteLine($"matched={cases.Length - failures}/{cases.Length}");
        return failures == 0 ? 0 : 1;
    }
}
