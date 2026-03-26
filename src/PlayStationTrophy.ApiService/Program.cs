using PlayStationTrophy.Services;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

// Register service interfaces
// TODO: Implement concrete service classes in Phase 3
builder.Services.AddScoped<IPlayStationAuthService>(sp =>
    throw new NotImplementedException("IPlayStationAuthService implementation pending"));

builder.Services.AddScoped<ITrophyService>(sp =>
    throw new NotImplementedException("ITrophyService implementation pending"));

builder.Services.AddScoped<IPlayStationApiClient>(sp =>
    throw new NotImplementedException("IPlayStationApiClient implementation pending"));

// Add health checks
builder.Services.AddHealthChecks()
    .AddCheck("basic", () => new HealthCheckResult(HealthStatus.Healthy, "Basic health check"));

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Map health check endpoints
app.MapHealthChecks("/health");
app.MapHealthChecks("/health/live");

app.MapDefaultEndpoints();

app.Run();
