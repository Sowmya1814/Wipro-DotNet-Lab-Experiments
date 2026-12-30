using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// YARP reverse proxy configuration
builder.Services.AddReverseProxy()
    .LoadFromConfig(
        builder.Configuration.GetSection("ReverseProxy"));

// Rate limiting: 5 requests per 30 seconds
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;

    options.AddFixedWindowLimiter("gateway-limit", limiter =>
    {
        limiter.PermitLimit = 5;
        limiter.Window = TimeSpan.FromSeconds(30);
        limiter.QueueLimit = 0;
        limiter.AutoReplenishment = true;
    });
});

// Response caching
builder.Services.AddOutputCache(options =>
{
    options.AddPolicy("catalog-cache", policy =>
        policy.Expire(TimeSpan.FromSeconds(60)));
});

var app = builder.Build();

var expectedKey = app.Configuration["Gateway:SubscriptionKey"];

if (string.IsNullOrWhiteSpace(expectedKey))
{
    throw new InvalidOperationException(
        "Gateway subscription key is not configured.");
}

app.UseRouting();

// Subscription key validation
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/gateway"))
    {
        if (!context.Request.Headers.TryGetValue(
                "Ocp-Apim-Subscription-Key", out var suppliedKey)
            || !string.Equals(
                suppliedKey.ToString(),
                expectedKey,
                StringComparison.Ordinal))
        {
            context.Response.StatusCode =
                StatusCodes.Status401Unauthorized;

            await context.Response.WriteAsJsonAsync(new
            {
                message = "Invalid or missing subscription key"
            });

            return;
        }
    }

    await next();
});

app.UseRateLimiter();
app.UseOutputCache();

// Gateway health endpoint
app.MapGet("/", () => Results.Ok(new
{
    service = "Experiment 10 API Gateway",
    status = "Running"
}));

// Sample non-sensitive catalog for cache demonstration
app.MapGet("/gateway/catalog", () => Results.Ok(new
{
    products = new[]
    {
        new { id = 1, name = "Laptop", price = 45000 },
        new { id = 2, name = "Mouse", price = 500 },
        new { id = 3, name = "Keyboard", price = 1200 }
    },
    generatedAt = DateTime.UtcNow
}))
.RequireRateLimiting("gateway-limit")
.CacheOutput("catalog-cache");

// Forward requests to the existing Product API
app.MapReverseProxy()
    .RequireRateLimiting("gateway-limit");

app.Run();