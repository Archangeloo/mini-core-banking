using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MiniCore.Api.Accounts;
using MiniCore.Api.People;
using MiniCore.Application.Accounts;
using MiniCore.Application.Common;
using MiniCore.Application.People;
using MiniCore.Domain.Accounts;
using MiniCore.Infrastructure.Persistence;
using MiniCore.Infrastructure.Security;

var builder = WebApplication.CreateBuilder(args);
// ========== Serviços: infraestrutura ==========
builder.Services.AddOpenApi();
builder.Services.AddDbContext<MiniCoreDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("MiniCore")));
builder.Services.AddProblemDetails();

// ========== Serviços: repositórios e transação ==========
builder.Services.AddScoped<IPersonRepository, PersonRepository>();
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IIdempotencyRepository, IdempotencyRepository>();

// ========== Serviços: casos de uso ==========
builder.Services.AddScoped<RegisterPersonService>();
builder.Services.AddScoped<LoginService>();
builder.Services.AddScoped<DepositService>();
builder.Services.AddScoped<WithdrawService>();

// ========== Serviços: segurança (senha e JWT) ==========
builder.Services.AddScoped<IPasswordHasher, IdentityPasswordHasher>();
builder.Services.AddScoped<ITokenService, JwtTokenService>();
builder.Services.AddAuthorization();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
{
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        IssuerSigningKey = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});

var app = builder.Build();

// ========== Pipeline (middlewares) ==========
app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

// ========== Endpoints: saúde ==========
app.MapGet("/healthz", () => Results.Ok("ok"))
    .WithName("HealthCheck");

app.MapGet("/readyz", async (MiniCoreDbContext db, CancellationToken ct) =>
    await db.Database.CanConnectAsync(ct)
        ? Results.Ok(new { status = "Ready" })
        : Results.StatusCode(StatusCodes.Status503ServiceUnavailable));

// ========== Endpoints: pessoas e autenticação ==========
app.MapPost("/people", async (RegisterPersonRequest request, RegisterPersonService service, CancellationToken ct) =>
{
    try
    {
        var id = await service.RegisterAsync(request.Name, request.Cpf, request.Email, request.Password, request.BirthDate, ct);
        return Results.Created($"/people/{id}", new { id });
    }
    catch (DuplicatePersonException ex)
    {
        return Results.Problem(statusCode: StatusCodes.Status409Conflict, title: "Cadastro duplicado.", detail: ex.Message);
    }
    catch (ArgumentException ex)
    {
        return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Dados inválidos.", detail: ex.Message);
    }
});

app.MapPost("/auth/login", async (LoginRequest request, LoginService service, CancellationToken ct, ITokenService tokenService) =>
{
    try
    {
        var id = await service.LoginAsync(request.Email, request.Password, ct);
        var token = tokenService.GenerateToken(id);
        return Results.Ok(new { token });
    }
    catch (InvalidCredentialsException ex)
    {
        return Results.Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Dados inválidos.", detail: ex.Message);
    }
});

app.MapGet("/people/me", (ClaimsPrincipal user) =>
{
    var id = user.FindFirst("sub")!.Value;
    return Results.Ok(new { id });
})
.RequireAuthorization();

// ========== Endpoints: contas ==========
app.MapGet("/accounts/me/balance", async (ClaimsPrincipal user, IAccountRepository accountRepository, CancellationToken ct) =>
{
    var sub = user.FindFirst("sub")!.Value;
    var personId = int.Parse(sub);

    var account = await accountRepository.GetByPersonIdAsync(personId, ct);

    if (account is null)
    {
        return Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Conta não encontrada.", detail: "Nenhuma conta encontrada para o usuário autenticado.");
    }

    return Results.Ok(new { balanceCents = account.BalanceCents });
})
.RequireAuthorization();

app.MapPost("/accounts/me/deposits", async (DepositRequest request, DepositService service, ClaimsPrincipal user, [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey, CancellationToken ct) =>
{
    var sub = user.FindFirst("sub")!.Value;
    var personId = int.Parse(sub);
    if (string.IsNullOrWhiteSpace(idempotencyKey))
    {
        return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Idempotency Key não pode estar vazio.");
    }
    try
    {
        var balanceCents = await service.DepositAsync(personId, request.AmountCents, idempotencyKey, ct);
        return Results.Ok(new { balanceCents });
    }
    catch (ArgumentException ex)
    {
        return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Dados inválidos.", detail: ex.Message);
    }
    catch (AccountNotFoundException ex)
    {
        return Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Conta não encontrada.", detail: ex.Message);
    }
    catch (IdempotencyKeyConflictException ex)
    {
        return Results.Problem(statusCode: StatusCodes.Status422UnprocessableEntity, title: "Chave de idempotência já utilizada.", detail: ex.Message);
    }
})
.RequireAuthorization();

app.MapPost("/accounts/me/withdrawals", async (WithdrawRequest request, WithdrawService service, ClaimsPrincipal user, [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey, CancellationToken ct) =>
{
    var sub = user.FindFirst("sub")!.Value;
    var personId = int.Parse(sub);
    if (string.IsNullOrWhiteSpace(idempotencyKey))
    {
        return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Idempotency Key não pode estar vazio.");
    }
    try
    {
        var balanceCents = await service.WithdrawAsync(personId, request.AmountCents, idempotencyKey, ct);
        return Results.Ok(new { balanceCents });
    }
    catch (ArgumentException ex)
    {
        return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Dados inválidos.", detail: ex.Message);
    }
    catch (AccountNotFoundException ex)
    {
        return Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Conta não encontrada.", detail: ex.Message);
    }
    catch (InsufficientFundsException ex)
    {
        return Results.Problem(statusCode: StatusCodes.Status422UnprocessableEntity, title: "Saldo insuficiente.", detail: ex.Message);
    }
    catch (IdempotencyKeyConflictException ex)
    {
        return Results.Problem(statusCode: StatusCodes.Status422UnprocessableEntity, title: "Chave de idempotência já utilizada.", detail: ex.Message);
    }
})
.RequireAuthorization();

app.Run();