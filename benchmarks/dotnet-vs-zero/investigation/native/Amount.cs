using System.Runtime.InteropServices;

public static class PixRuleNative
{
    [UnmanagedCallersOnly(EntryPoint = "pix_require_positive")]
    public static int RequirePositive(long cents) => cents > 0 ? 0 : 1;
}
