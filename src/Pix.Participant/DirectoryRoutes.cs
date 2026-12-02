using Microsoft.Extensions.Caching.Memory;

public static class DirectoryRoutes
{
    // Synthetic directory, with a bounded journal for test observations by correlation ID.
    public static void MapPixDirectory(this WebApplication app)
    {
        var journal = new MemoryCache(new MemoryCacheOptions { SizeLimit = 2048 });
        app.Lifetime.ApplicationStopped.Register(journal.Dispose);
        app.MapGet("/diretorio/{chave}", (string chave, HttpRequest request) =>
        {
            if (Guid.TryParse(request.Headers["X-Correlation-Id"].ToString(), out var id))
            {
                lock (journal)
                {
                    journal.TryGetValue<int>(id, out var count);
                    journal.Set(id, count + 1, new MemoryCacheEntryOptions()
                        .SetSize(1).SetAbsoluteExpiration(TimeSpan.FromMinutes(5)));
                }
            }
            return chave switch
            {
                "lab-chave-b" => Results.Ok(new { chave, recebedor = "conta-b" }),
                "lab-indisponivel" => Results.StatusCode(503),
                _ => Results.NotFound()
            };
        });
        app.MapGet("/lab/diretorio/consultas/{id:guid}", (Guid id) =>
            Results.Ok(new { consultas = journal.Get<int>(id) }));
    }
}
