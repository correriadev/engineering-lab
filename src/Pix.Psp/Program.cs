using Pix.Domain;
using Pix.Psp;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Pix")
    ?? throw new InvalidOperationException("Set ConnectionStrings__Pix to the SQL Server Pix database.");
builder.Services.AddSingleton(new PixStore(connectionString));
builder.Services.AddPixReadServices(builder.Configuration);
var signingKey = builder.Configuration["PixAuth:SigningKey"];
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = "engineering-lab",
        ValidateAudience = true,
        ValidAudience = "pix-refund",
        ValidateLifetime = true,
        RequireExpirationTime = true,
        ValidateIssuerSigningKey = true,
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
        IssuerSigningKeys = !string.IsNullOrEmpty(signingKey) && Encoding.UTF8.GetByteCount(signingKey) >= 32
            ? [new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey))]
            : [],
        ClockSkew = TimeSpan.Zero
    };
});
builder.Services.AddAuthorization();
if (builder.Configuration.GetValue("Projection:Enabled", true))
    builder.Services.AddHostedService<StatementProjector>();

var app = builder.Build();
await app.Services.GetRequiredService<PixStore>().InitializeAsync(app.Lifetime.ApplicationStopping);
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.Use(async (context, next) =>
{
    try
    {
        await next(context);
    }
    catch (PixRuleException error)
    {
        var status = error.Code switch
        {
            "receiver_not_authorized" => StatusCodes.Status403Forbidden,
            "account_not_found" or "payment_not_found" => StatusCodes.Status404NotFound,
            "idempotency_conflict" or "insufficient_funds" or "invalid_original" or
            "refund_exceeds_original" or "conflicting_result" or "conflicting_event" => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest
        };
        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new { code = error.Code }, context.RequestAborted);
    }
});

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGet("/health/ready", async (PixStore store, CancellationToken ct) =>
{
    var ready = await store.IsReadyAsync(ct);
    return Results.Json(new { status = ready ? "ready" : "sql_unavailable" },
        statusCode: ready ? StatusCodes.Status200OK : StatusCodes.Status503ServiceUnavailable);
});
app.MapPost("/pix/payments", async (StartPayment body, HttpRequest http, PixStore store, CancellationToken ct) =>
{
    var payment = await store.CreatePaymentAsync(
        RequiredHeader(http, "X-Client-Id"), RequiredHeader(http, "Idempotency-Key"),
        new PaymentRequest(body.Payer, body.Receiver, body.AmountCents), ct);
    return Results.Accepted($"/pix/payments/{payment.PaymentId}", payment);
});
app.MapGet("/pix/payments/{id:guid}", async (Guid id, PixStore store, CancellationToken ct) =>
{
    var payment = await store.GetPaymentAsync(id, ct);
    return payment is null ? Results.NotFound(new { code = "payment_not_found" }) : Results.Ok(payment);
});
app.MapPost("/pix/payments/{id:guid}/refunds", async (Guid id, Refund body, HttpContext context, PixStore store, CancellationToken ct) =>
{
    var receiver = context.User.FindFirst("sub")?.Value;
    if (string.IsNullOrWhiteSpace(receiver) || receiver.Length > 100 || receiver != receiver.Trim() || receiver.Any(char.IsControl))
        return Results.Unauthorized();
    var refund = await store.CreateRefundAsync(
        RequiredHeader(context.Request, "X-Client-Id"), RequiredHeader(context.Request, "Idempotency-Key"), id, body.AmountCents,
        receiver, ct);
    return Results.Accepted($"/pix/payments/{refund.PaymentId}", refund);
}).RequireAuthorization();
app.MapGet("/accounts/{id}", async (string id, PixStore store, CancellationToken ct) =>
{
    var account = await store.GetAccountAsync(id, ct);
    return account is null ? Results.NotFound(new { code = "account_not_found" }) : Results.Ok(account);
});
app.MapGet("/pix/payments/{id:guid}/history", async (Guid id, PixStore store, CancellationToken ct) =>
{
    var history = await store.GetHistoryAsync(id, ct);
    return history.Count == 0 ? Results.NotFound(new { code = "payment_not_found" }) : Results.Ok(history);
});
app.MapGet("/pix/statement/{id}", async (string id, PixStore store, CancellationToken ct) =>
    Results.Ok(await store.GetStatementAsync(id, ct)));
app.MapPixReads();
app.Run();

static string RequiredHeader(HttpRequest request, string header)
{
    if (!request.Headers.TryGetValue(header, out var values) || values.Count != 1 || string.IsNullOrWhiteSpace(values[0]))
        throw new PixRuleException("invalid_header");
    return values[0]!;
}

internal sealed record StartPayment(string Payer, string Receiver, long AmountCents);
internal sealed record Refund(long AmountCents);
