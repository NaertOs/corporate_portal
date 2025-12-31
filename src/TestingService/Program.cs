var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.Authority = "http://auth-service";
        options.Audience = "testing-api";
        options.RequireHttpsMetadata = false;
    });
builder.Services.AddAuthorization();
var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/api/testing/tests", (HttpContext ctx) =>
{
    var userId = ctx.User.FindFirst("sub")?.Value ?? "unknown";
    return Results.Ok(new {
        message = $"Hello, user {userId}!",
        tests = new[] { "Onboarding Test", "Security Awareness" }
    });
}).RequireAuthorization();

app.Run();