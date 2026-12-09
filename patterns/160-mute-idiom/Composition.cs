namespace InstantPayments.Lessons.Operations.Composition;

public static class OptionalNotice
{
    public static bool Send(Action deliver)
    {
        try { deliver(); return true; }
        catch (IOException) { return false; }
    }
}
