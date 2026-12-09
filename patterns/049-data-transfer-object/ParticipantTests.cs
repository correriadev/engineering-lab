using System.Text.Json;
using Pix.Lessons.Core.Contracts;

namespace Pix.Lessons.Core.Tests;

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
