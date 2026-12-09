using Microsoft.EntityFrameworkCore;
using MiniCore.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<MiniCoreDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("MiniCore")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/healthz", () => Results.Ok("ok"))
    .WithName("HealthCheck");


app.MapGet("/readyz", async (MiniCoreDbContext db, CancellationToken ct) =>
    await db.Database.CanConnectAsync(ct)
        ? Results.Ok(new { status = "Ready" })
        : Results.StatusCode(StatusCodes.Status503ServiceUnavailable));
app.Run();