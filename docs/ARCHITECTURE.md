# System Architecture

## Overview

PlayStation Trophy Viewer uses a **distributed application architecture** with .NET Aspire orchestration. The design combines clean layered architecture for domain logic with Aspire's service orchestration, logging, and observability.

### Distributed Application Structure

```
┌──────────────────────────────────────────────────────────────┐
│           PlayStationTrophy.AppHost (Aspire Orchestration)   │
├──────────────────────────────────────────────────────────────┤
│  - Registers PlayStationTrophy.ApiService                    │
│  - Registers PlayStationTrophy.Web (frontend)                │
│  - Registers Redis cache                                     │
│  - Configures health checks                                  │
│  - Manages service discovery                                 │
└──────────────────────────────────────────────────────────────┘
        │                           │                    │
        ▼                           ▼                    ▼
┌──────────────────┐  ┌────────────────────┐  ┌─────────────┐
│ ApiService       │  │ Web (Blazor WASM)  │  │ Redis Cache │
│ (ASP.NET Core)   │  │                    │  │             │
└──────────────────┘  └────────────────────┘  └─────────────┘
```

## Service Defaults

**PlayStationTrophy.ServiceDefaults** provides shared infrastructure:

- **Serilog Logging**: Structured logging with JSON output
- **OpenTelemetry**: Distributed tracing and metrics
- **Service Discovery**: Built-in naming resolution between services
- **Resilience Policies**: Retry, circuit breaker, timeout handling
- **Health Checks**: Readiness and liveness probes

All services inherit these defaults via `builder.AddServiceDefaults()` in Program.cs.

## Domain Architecture (Within PlayStationTrophy.ApiService)

The API service uses a clean layered architecture:

```
┌─────────────────────────────────────────────────────────────┐
│           PlayStationTrophy.Web (Blazor WASM)               │
│                  Runs in browser                            │
└────────────────┬────────────────────────────────┬───────────┘
                 │ HTTP/REST                      │
┌────────────────▼────────────────────────────────▼───────────┐
│         PlayStationTrophy.ApiService (ASP.NET Core)         │
├─────────────────────────────────────────────────────────────┤
│  Controllers/ - HTTP endpoints, request/response handling   │
│  Services/ - Business logic, interfaces                     │
│  Models/ - Domain entities, exceptions                      │
├─────────────────────────────────────────────────────────────┤
│  Program.cs - DI container, middleware configuration        │
└─────────────────────────────────────────────────────────────┘
           │                              │
           │ HTTP REST                    │ Redis Connection
           ▼                              ▼
    ┌──────────────────┐         ┌──────────────┐
    │  PlayStation API │         │  Redis Cache │
    │   (m.np...)      │         │  (Aspire)    │
    └──────────────────┘         └──────────────┘
```

## Layer Responsibilities

### Controllers (Presentation Layer)

**Location**: `PlayStationTrophy.ApiService/Controllers/`

**Responsibilities**:

- Handle HTTP requests/responses
- Request validation and error responses
- CORS, authentication headers, rate limiting
- Convert domain models to API DTOs (request/response contracts)
- OpenAPI/Swagger documentation

**Key Skills**:

- Fast request routing
- Proper HTTP status codes
- Cleaner DTOs vs domain models

### Services (Business Logic Layer)

**Location**: `PlayStationTrophy.ApiService/Services/`

**Responsibilities**:

- Core business logic (trophy retrieval, caching strategy)
- Service interfaces for dependency injection
- Authentication and token management
- External API client integration
- Error handling and logging

**Key Services**:

- `IPlayStationAuthService` - OAuth2 token exchange
- `ITrophyService` - Trophy data retrieval with caching
- `IPlayStationApiClient` - PlayStation API communication

### Models (Domain Layer)

**Location**: `PlayStationTrophy.ApiService/Models/`

**Responsibilities**:

- Domain entities and value objects
- Custom exceptions
- No external dependencies
- Pure domain models (POCO classes)

**Key Types**:

- `TrophyTitle`, `Trophy`, `TrophyProfileSummary` - Domain entities
- `PsnException`, `PsnAuthenticationException`, `PsnApiRateLimitException` - Custom exceptions
- `Result<T>` - Success/failure pattern

## Data Flow

### Getting Trophy Titles

```
1. Frontend sends: GET /api/trophies/me/titles
2. TrophiesController receives request
3. Validates input: userId, limit, offset
4. Calls ITrophyService.GetUserTrophyTitlesAsync()
5. TrophyService checks distributed cache
   └─ If cached: return cached data
6. If not cached:
   └─ TrophyService calls PlayStationApiClient
   └─ Client makes HTTP GET to PlayStation API
   └─ Parses JSON response into DTOs
   └─ Converts DTOs to domain models
   └─ Stores in cache
7. TrophyService returns Result<TrophyTitle[]>
8. Controller converts to TrophyTitleResponse DTOs
9. Returns 200 OK with JSON response
```

### Authentication Flow

```
1. User provides npsso token to frontend
2. Frontend sends to backend: POST /api/auth/token
3. PlayStationAuthService receives npsso
4. Exchanges for authorization code via OAuth
5. Exchanges code for access token
6. Returns access token to frontend
7. Frontend stores token (secure storage)
8. Frontend includes in Authorization header for API calls
```

## Design Patterns Used

### Result<T> Pattern

Operations return typed results instead of throwing exceptions:

```csharp
public interface ITrophyService
{
    Task<Result<IEnumerable<TrophyTitle>>> GetUserTrophyTitlesAsync(string userId);
}

// Usage
var result = await trophyService.GetUserTrophyTitlesAsync("user123");
if (result.Success)
{
    DisplayTitles(result.Data!);
}
else
{
    DisplayError(result.Error!);
}
```

Benefits:

- Explicit success/failure paths
- No hidden exceptions
- Easier testing and mocking

### Service Layer Pattern

Business logic abstracted into interfaces, injected into controllers:

```csharp
public class TrophiesController(ITrophyService trophyService) : ControllerBase
{
    [HttpGet("{userId}/titles")]
    public async Task<ActionResult> GetTitles(string userId)
    {
        var result = await trophyService.GetUserTrophyTitlesAsync(userId);
        return result.Success ? Ok(result.Data) : BadRequest(result.Error);
    }
}
```

Benefits:

- Loose coupling between layers
- Easy to test (mock ITrophyService)
- Dependency injection container handles lifecycle

### Dependency Injection

All dependencies injected via constructor to enable:

- **Testability**: Mock services for unit tests
- **Loose Coupling**: No direct instantiation
- **Configuration**: Change implementations via DI container

### Caching Strategy

- **Titles**: Cache 1 hour (static data)
- **Trophy Details**: Cache 24 hours (static data)
- **Earned Status**: Cache 30 minutes (changes frequently)
- **Profile Summary**: Cache 1 hour

**Cache Key Pattern**: `{operation}_{userId}_{parameters}`

## Error Handling

### Exception Hierarchy

```csharp
Exception
├── PsnException (all PSN-related)
│   ├── PsnAuthenticationException (token/auth issues)
│   ├── PsnApiRateLimitException (rate limit hit)
│   └── PsnApiException (general API errors)
```

All custom exceptions inherit from `PsnException` and are defined in `PlayStationTrophy.ApiService/Models/Exceptions/`.

### API Error Response

```json
{
  "status": 400,
  "message": "Failed to fetch trophy titles",
  "details": "Invalid user ID",
  "timestamp": "2024-03-26T10:30:00Z"
}
```

Global exception handler in `Program.cs` catches all exceptions and returns appropriate HTTP status codes.

## Performance Considerations

### Caching

- Distributed Redis cache for multi-instance deployments
- Falls back to in-memory cache in development
- Cache invalidation on user updates
- Reduces API calls and improves response time

### Rate Limiting

- PlayStation API: 300 requests per 15 minutes
- Client tracks remaining quota
- Implements exponential backoff
- Returns 429 with Retry-After header

### HTTP Optimization

- Connection pooling via HttpClientFactory
- Reasonable timeouts (30 seconds)
- Compression on responses (gzip)
- Conditional requests (ETag, Last-Modified)

## Security Architecture

### Authentication

- PSN OAuth 2.0 flow for user verification
- No direct password handling
- Access token validity ~60 minutes
- Automatic token refresh on expiration

### Authorization

- User can only access their own trophy data
- Other user data requires permission
- Enforce in TrophyService checks

### Data Protection

- HTTPS enforced
- No secrets in logs
- CORS restricts cross-origin requests
- Content Security Policy headers

## Scalability

### Horizontal Scaling

- Stateless API (can run multiple instances)
- Distributed cache (Redis) replaces in-memory
- Load balancer distributes requests
- Database (if added) with connection pooling

### Vertical Scaling

- Caching reduces database load
- Async/await prevents thread pool starvation
- Resource-efficient .NET implementation

## Testing Strategy

### Unit Tests (xUnit)

- Service logic with mocked dependencies
- Exception handling
- Mapping logic

### Integration Tests (if added)

- End-to-end API calls
- Cache behavior
- Database operations

### Test Coverage Goals

- Core services: 80%+ coverage
- Infrastructure: 70%+ coverage
- Controllers: 60%+ coverage

## Deployment Architecture

### Development

- **Local Aspire**: Run `PlayStationTrophy.AppHost` locally
  - Orchestrates ApiService + Web + Redis
  - OpenTelemetry dashboard for observability
  - All logs and traces captured locally

### Staging/Production

- **Aspire Deployment**: Azure Container Instances or App Service
  - AppHost deployed to manage services
  - Service discovery between ApiService and Web
- **Frontend**: Azure Static Web App
  - Blazor WASM served globally with CDN
  - Automatic builds from main branch via GitHub Actions

- **Backend**: Azure Container Instance
  - PlayStationTrophy.ApiService in Docker container
  - Auto-scaling based on load

- **Cache**: Azure Cache for Redis
  - Distributed caching across instances

- **Monitoring**: Azure Application Insights
  - Collection point for OpenTelemetry traces
  - Logs, metrics, and alerts

## Future Enhancements

### Potential Improvements

1. **Database**: Store user preferences, bookmarks
2. **Notifications**: Alert on trophy unlocks
3. **Social Features**: Trophy comparisons, leaderboards
4. **Caching Strategy**: TTL per trophy group
5. **Analytics**: Popular games, completion rates
6. **Admin Panel**: Monitor API usage, health checks

---

For more details on specific components, see:

- [API-INTEGRATION.md](API-INTEGRATION.md) - PlayStation API details
- [DEPLOYMENT.md](DEPLOYMENT.md) - Deployment configuration
- [CLAUDE.md](/CLAUDE.md) - Architecture decision guidance
