using System.Text.Json.Serialization;
using MahiSlots.Api.Authentication;
using MahiSlots.Api.Observability;
using MahiSlots.Application.Reconciliation;
using MahiSlots.Core.Interfaces;
using MahiSlots.Infrastructure.Persistence;
using MahiSlots.Infrastructure.Persistence.Repositories;
using MahiSlots.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Serilog
    builder.Host.UseSerilog((ctx, lc) => lc
        .ReadFrom.Configuration(ctx.Configuration)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Application", "MahiSlots")
        .WriteTo.Console());

    // Database
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

    // Repositories
    builder.Services.AddScoped<IUserRepository, UserRepository>();
    builder.Services.AddScoped<IWalletRepository, WalletRepository>();
    builder.Services.AddScoped<ISessionRepository, SessionRepository>();
    builder.Services.AddScoped<ISpinRepository, SpinRepository>();
    builder.Services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());

    // Auth
    builder.Services.AddSingleton<IAuthService>(
        new GoogleAuthService(builder.Configuration["Google:ClientId"] ?? ""));

    builder.Services.AddAuthentication("Session")
        .AddScheme<AuthenticationSchemeOptions, SessionAuthenticationHandler>("Session", null);
    builder.Services.AddAuthorization();

    // MediatR
    builder.Services.AddMediatR(cfg =>
        cfg.RegisterServicesFromAssemblyContaining<MahiSlots.Application.AssemblyMarker>());

    // Metrics
    builder.Services.AddSingleton<MahiSlotsMetrics>();

    // Reconciliation
    builder.Services.AddScoped<IReconciliationRepository, ReconciliationRepository>();
    builder.Services.AddScoped<ReconciliationService>();
    builder.Services.AddHostedService<MahiSlots.Api.Services.ReconciliationBackgroundService>();

    // Health checks
    var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
    var healthChecks = builder.Services.AddHealthChecks();
    if (!string.IsNullOrEmpty(connStr))
        healthChecks.AddNpgSql(connStr, name: "postgresql", tags: ["ready"]);

    // Controllers + Swagger
    builder.Services.AddControllers()
        .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    var app = builder.Build();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseSerilogRequestLogging();
    app.UseMiddleware<MahiSlots.Api.Middleware.CorrelationIdMiddleware>();
    app.UseHttpsRedirection();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    // Health endpoints
    app.MapHealthChecks("/health/live", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
    {
        Predicate = _ => false, // Liveness: always 200 if app is running
    });
    app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("ready"),
    });

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program { } // For WebApplicationFactory
