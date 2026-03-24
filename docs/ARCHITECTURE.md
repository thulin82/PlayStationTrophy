# System Architecture

## Overview

PlayStation Trophy Viewer uses a modern layered architecture with clear separation of concerns:

```
┌─────────────────────────────────────────────────────────────┐
│                        Frontend (Blazor/Vite)               │
│                    Runs in browser (WASM)                   │
└────────────────┬────────────────────────────────┬───────────┘
                 │ HTTP/REST                      │ HTTP/REST
┌────────────────▼────────────────────────────────▼───────────┐
│                   ASP.NET Core API Layer                     │
│                    (PSN.Api project)                         │
├─────────────────────────────────────────────────────────────┤
│  Controllers │ DTOs │ Validation │ CORS │ Error Handling   │
├─────────────────────────────────────────────────────────────┤
│  Domain Services (ITrophyService, IPlayStationAuthService)  │
│                    (PSN.Core project)                        │
├─────────────────────────────────────────────────────────────┤
│  Infrastructure Services (IPlayStationApiClient, etc)       │
│              Caching │ External APIs                         │
│                  (PSN.Infrastructure project)                │
└─────────────────────────────────────────────────────────────┘
           │                              │
           │ HTTP REST                    │ Distributed Cache
           ▼                              ▼
    ┌──────────────────┐         ┌──────────────┐
    │  PlayStation API │         │  Redis Cache │
    │   (m.np...)      │         │              │
    └──────────────────┘         └──────────────┘
```

## Layer Responsibilities

### PSN.Api (Presentation Layer)

**Responsibilities**:

- Handle HTTP requests/responses
- Request validation and error responses
- CORS, authentication headers
- Convert domain models to API DTOs
- Scalar/OpenAPI documentation

**Key Files**:

- `Controllers/` - Request handlers
- `Dtos/` - API request/response models
- `Program.cs` - Dependency injection, middleware

### PSN.Core (Domain Layer)

**Responsibilities**:

- Domain entities and value objects
- Business logic interfaces
- Custom exceptions
- No external dependencies
- Pure domain models

**Key Files**:

- `Models/` - Domain entities
- `Services/` - Service interfaces
- `Exceptions/` - Custom exceptions

### PSN.Infrastructure (Infrastructure Layer)

**Responsibilities**:

- External API client implementation
- Caching logic
- HTTP communication
- Data transformation
- Authentication token management

**Key Files**:

- `PlayStationApi/` - PlayStation API client
- Caching strategies
- DTO mapping to domain models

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

### Service Pattern

Services provide business logic abstraction:

```csharp
public interface ITrophyService
{
    Task<Result<IEnumerable<TrophyTitle>>> GetUserTrophyTitlesAsync(...);
}
```

### Result<T> Pattern

Operations return typed results instead of throwing:

```csharp
var result = await service.GetTrophiesAsync();
if (result.Success)
{
    ProcessData(result.Data!);
}
else
{
    HandleError(result.Error!);
}
```

### Dependency Injection

All dependencies injected via constructor to enable:

- Testability (mock services)
- Loose coupling
- Configuration-based selection

### Caching Strategy

- **Titles**: Cache 1 hour (static data)
- **Trophy Details**: Cache 24 hours (static data)
- **Earned Status**: Cache 30 minutes (changes frequently)
- **Profile Summary**: Cache 1 hour

**Cache Key Pattern**: `{operation}_{userId}_{parameters}`

## Error Handling

### Exception Hierarchy

```
Exception
├── PsnException (all PSN-related)
│   ├── PsnAuthenticationException (token/auth issues)
│   ├── PsnApiRateLimitException (rate limit hit)
│   └── PsnApiException (general API errors)
```

### API Error Response

```json
{
  "message": "Failed to fetch trophy titles",
  "statusCode": 400,
  "details": "Invalid user ID"
}
```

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

- Local .NET 10 SDK
- Optional local Redis
- Frontend dev server

### Staging/Production

- Azure Static Web App (frontend)
- Azure Container Instance or App Service (API)
- Azure Cache for Redis
- Azure Application Insights (monitoring)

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
