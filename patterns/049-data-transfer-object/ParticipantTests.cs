using System.Text.Json;
using InstantPayments.Lessons.Core.Contracts;

namespace InstantPayments.Lessons.Core.Tests;

public class ParticipantTests
{

    [Fact]
    public void DtoExcludesInternalReservationKey()
    {
        var row = new StoredPayment("P1", 8000, "private-key");
        using var response = JsonDocument.Parse(JsonSerializer.Serialize(PaymentView.From(row)));
        Assert.Equal(new[] { "Cents", "Id" }, response.RootElement.EnumerateObject().Select(p => p.Name).Order());
        Assert.Contains("private-key", JsonSerializer.Serialize(row));
    }
}
