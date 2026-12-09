namespace InstantPayments.Lessons.Operations.Composition;

public sealed class ParticipantOptions { public string Address { get; set; } = ""; }
public sealed class SharedOptions
{
    private static string address = "";
    public string Address { get => address; set => address = value; }
}
