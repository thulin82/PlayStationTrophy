# .NET Project Setup & Best Practices

This skill covers scaffolding and maintaining .NET 10 projects with modern patterns.

## Project Structure Setup

### Creating the Solution

```bash
# Create solution
dotnet new sln -n PlayStationTrophyApp

# Create projects
dotnet new classlib -n PSN.Core
dotnet new classlib -n PSN.Infrastructure
dotnet new web -n PSN.Api
dotnet new xunit -n PSN.Api.Tests

# Add to solution
dotnet sln add PSN.Core PSN.Infrastructure PSN.Api PSN.Api.Tests

# Add project references
cd PSN.Api
dotnet add reference ../PSN.Core ../PSN.Infrastructure
cd ../PSN.Infrastructure
dotnet add reference ../PSN.Core
```

### Essential NuGet Packages

**Core project:**

- No external dependencies (keep pure domain logic)

**Infrastructure project:**

- `Microsoft.Extensions.Http` - HTTP client factory
- `Microsoft.Extensions.Caching.StackExchangeRedis` - Redis caching
- `Serilog` - Structured logging
- `Serilog.Sinks.Console` - Console sink

**API project:**

- `Microsoft.AspNetCore.OpenApi` - OpenAPI spec generation
- `Scalar.AspNetCore` - Modern OpenAPI UI
- `FluentValidation.AspNetCore` - Input validation
- `MediatR` - CQRS pattern (optional)
- `AutoMapper` - DTO mapping

**Tests project:**

- `Moq` - Mocking
- `FluentAssertions` - Better assertions

## Configuration Patterns

### appsettings.json Structure

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "PlayStationTrophy": "Debug"
    }
  },
  "PlayStationApi": {
    "BaseUrl": "https://m.np.playstation.com/api/trophy/v1",
    "ClientId": "09515159-7237-4370-9b40-3806e67c0891",
    "RateLimitPerMinute": 300,
    "CacheDuration": "01:00:00"
  },
  "Caching": {
    "Enabled": true,
    "RedisConnection": "localhost:6379"
  }
}
```

### Dependency Injection Setup

```csharp
// Program.cs
var builder = WebApplicationBuilder.CreateBuilder(args);

// Add services
builder.Services.AddHttpClient<IPlayStationApiClient, PlayStationApiClient>();
builder.Services.AddScoped<ITrophyService, TrophyService>();
builder.Services.AddScoped<IPlayStationAuthService, PlayStationAuthService>();

// Add caching
if (builder.Configuration.GetValue<bool>("Caching:Enabled"))
{
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = builder.Configuration["Caching:RedisConnection"];
    });
}

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddCors(options => options.AddPolicy("AllowFrontend", policy =>
{
    policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
          .AllowAnyHeader()
          .AllowAnyMethod();
}));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseCors("AllowFrontend");
app.MapControllers();

app.Run();
```

## API Conventions

### Controller Structure

```csharp
[ApiController]
[Route("api/[controller]")]
public class TrophiesController : ControllerBase
{
    private readonly ITrophyService _trophyService;

    [HttpGet("{userId}/titles")]
    [ProducesResponseType(typeof(TrophyTitlesDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<TrophyTitlesDto>> GetUserTitles(
        string userId,
        [FromQuery] int limit = 100,
        [FromQuery] int offset = 0)
    {
        var result = await _trophyService.GetUserTrophyTitlesAsync(userId, limit, offset);
        return Ok(result);
    }
}
```

### DTO Standards

```csharp
// Always use records for DTOs
public record TrophyTitleDto(
    string NpCommunicationId,
    string Title,
    string Platform,
    int Progress,
    TrophySummaryDto TrophySummary,
    DateTime LastUpdated
);

// Use nullable for optional fields
public record TrophySummaryDto(
    int Bronze,
    int Silver,
    int Gold,
    int Platinum
);
```

## Testing Patterns

### Unit Test Template

```csharp
public class TrophyServiceTests
{
    private readonly Mock<IPlayStationApiClient> _mockApiClient;
    private readonly TrophyService _sut; // System Under Test

    public TrophyServiceTests()
    {
        _mockApiClient = new Mock<IPlayStationApiClient>();
        _sut = new TrophyService(_mockApiClient.Object);
    }

    [Fact]
    public async Task GetUserTrophies_WithValidUserId_ReturnsSuccess()
    {
        // Arrange
        var userId = "test-user";
        var expected = new TrophyTitlesResponse(/* mock data */);
        _mockApiClient
            .Setup(x => x.GetUserTrophyTitlesAsync(userId, It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _sut.GetUserTrophiesAsync(userId);

        // Assert
        result.Should().NotBeNull();
        _mockApiClient.Verify(x => x.GetUserTrophyTitlesAsync(userId, 100, 0), Times.Once);
    }
}
```

## Tips for Claude Assistance

Ask for help with:

- "Generate a controller for [feature] with proper validation"
- "Create a service that handles [scenario] with error handling"
- "How should I structure the database models for [entity]?"
- "Review this dependency injection setup for [pattern]"
- "What's the best way to implement [cross-cutting concern] in .NET 10?"

Include the specific error messages or context when asking.
