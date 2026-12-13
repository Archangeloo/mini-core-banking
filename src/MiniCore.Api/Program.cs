using Microsoft.EntityFrameworkCore;
using MiniCore.Api.People;
using MiniCore.Application.People;
using MiniCore.Infrastructure.Persistence;
using MiniCore.Infrastructure.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<MiniCoreDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("MiniCore")));
builder.Services.AddScoped<IPasswordHasher, IdentityPasswordHasher>();
builder.Services.AddScoped<IPersonRepository, PersonRepository>();
builder.Services.AddScoped<RegisterPersonService>();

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

app.MapPost("/people", async (RegisterPersonRequest request, RegisterPersonService service, CancellationToken ct) =>
{
    try
    {
        var id = await service.RegisterAsync(request.Name, request.Cpf, request.Email, request.Password, request.BirthDate, ct);
        return Results.Created($"/people/{id}", new { id });
    }
    catch (InvalidOperationException ex)
    {
        return Results.Conflict(new {error = ex.Message});
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new {error = ex.Message});
    }

});
app.Run();