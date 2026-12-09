using System.Text.Json;

namespace InstantPayments.Lessons.Operations.Composition;

public interface IPartnerStatus { Task<string> Get(string id); }
public sealed class HttpPartner(HttpClient http) : IPartnerStatus
{
    public async Task<string> Get(string id)
    {
        using var response = await http.GetAsync("settlements/" + Uri.EscapeDataString(id));
        response.EnsureSuccessStatusCode();
        using var payload = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return payload.RootElement.GetProperty("status").GetString() ?? throw new FormatException("status");
    }
}
public sealed class MemoryPartner(IReadOnlyDictionary<string,string> states) : IPartnerStatus
{
    public Task<string> Get(string id) => Task.FromResult(states[id]);
}
