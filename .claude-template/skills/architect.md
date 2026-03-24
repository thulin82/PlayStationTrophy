# Architecture & Design Decisions

This skill helps with system architecture decisions for the PSN Trophy Viewer project.

## System Components

### Backend Components

1. **API Layer** (PSN.Api project)
   - ASP.NET Core controllers
   - Request/response DTOs
   - API documentation with OpenAPI/Scalar

2. **Core Layer** (PSN.Core project)
   - Domain entities
   - Business logic
   - Service interfaces
   - Custom exceptions

3. **Infrastructure Layer** (PSN.Infrastructure project)
   - External API clients (PlayStation API)
   - Database/cache implementations
   - Email, logging services
   - Authentication handlers

### Frontend Components

- **Pages/Views**: User interface screens
- **Components**: Reusable UI elements
- **Services**: HTTP communication, state management
- **Models**: TypeScript interfaces matching API DTOs

## Design Patterns to Apply

### Service Pattern

```csharp
public interface ITrophyService
{
    Task<Result<TrophyListDto>> GetUserTrophiesAsync(string userId);
    Task<Result<TrophyDetailDto>> GetTrophyDetailAsync(string trophyId);
}

public class TrophyService : ITrophyService
{
    private readonly IPlayStationApiClient _apiClient;
    private readonly ICacheService _cache;

    public TrophyService(IPlayStationApiClient apiClient, ICacheService cache)
    {
        _apiClient = apiClient;
        _cache = cache;
    }
}
```

### Repository Pattern

For data access - abstract storage implementation details.

### Result Pattern

Return typed results instead of throwing exceptions:

```csharp
public record Result<T>(bool Success, T? Data, string? Error);
```

## Error Handling Strategy

Define specific exceptions:

- `PsnAuthenticationException` - Token expired/invalid
- `PsnApiRateLimitException` - Rate limit exceeded
- `PsnApiException` - General API errors

## Caching Strategy

- Cache trophy lists for 1 hour
- Cache individual trophy details for 24 hours
- Implement cache invalidation on user update
- Use distributed cache for multi-instance deployments

## When to Ask Claude

- "How should I structure [component]?"
- "What's the best pattern for [scenario]?"
- "Should I use [pattern A] or [pattern B]? Here's the context..."
- "Can you design a system for [requirement]?"

Include current architecture context and specific trade-offs to evaluate.
