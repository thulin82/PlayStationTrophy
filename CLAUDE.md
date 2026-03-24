# PlayStation Trophy Viewer - Claude AI Configuration

## Project Overview

PSN Trophy Viewer is a web application that fetches and displays PlayStation Network trophies using the PlayStation Trophies API v2. Built with C# (.NET 10) backend and modern frontend, deployed as Azure Static Web App with CI/CD.

## Architecture Principles

### Technology Stack

- **Backend**: C# .NET 10 with clean architecture
- **Frontend**: Blazor (preferred for seamless C# integration) or modern Vite/React
- **External API**: PlayStation Trophies API v2
- **Deployment**: Azure Static Web App with GitHub Actions CI/CD
- **Authentication**: PSN OAuth flow with token management

### Code Standards

#### Naming Conventions

- C#: PascalCase for classes, methods, properties; camelCase for local variables
- Interfaces prefixed with `I`: `IPlayStationService`, `ITrophyRepository`
- Async methods suffixed with `Async`: `GetTrophiesAsync()`
- Constants: UPPER_SNAKE_CASE

#### Folder Structure

```
src/
├── Backend/
│   ├── PSN.Api/              # API layer
│   ├── PSN.Core/             # Business logic & entities
│   ├── PSN.Infrastructure/    # External services, DB
│   └── PSN.Api.Tests/        # Unit tests
├── Frontend/
│   ├── blazor-app/ or vite-app/
│   └── public/
docs/
├── ARCHITECTURE.md           # System design
├── API-INTEGRATION.md        # PlayStation API setup
└── DEPLOYMENT.md             # Azure setup guide
```

#### C# Best Practices

- Use dependency injection for all services
- Implement repository pattern for data access
- Use async/await throughout
- Create custom exceptions extending `Exception`
- Use nullable reference types (`#nullable enable`)

#### Error Handling

- Wrap external API calls in try-catch with logging
- Create domain-specific exceptions (`PsnAuthenticationException`, `ApiRateLimitException`)
- Return Result<T> pattern for operations (Success/Failure)

### Project Structure Rules

1. **Separation of Concerns**: Business logic in Core, infrastructure in Infrastructure
2. **DRY Principle**: Shared utilities in common projects
3. **SOLID Principles**: Dependency injection, interface segregation
4. **Security**: Never commit secrets (use appsettings.secrets.json, key vault)

## AI Collaboration Patterns

When working with Claude on this project:

### For Architecture Decisions

- Describe the requirement clearly with context
- Ask for modern .NET 10 patterns
- Request code following SOLID principles
- Specify if clean architecture is required

### For PlayStation API Integration

- Reference API v2 documentation when making changes
- Always implement proper error handling for rate limits
- Test authentication token refresh flow
- Handle both PS3/PS4 (trophy endpoint) and PS5 (trophy2 endpoint)

### For Frontend Development

- If using Blazor: emphasize server-side or WASM component models
- If using Vite: request TypeScript with proper types
- Include accessibility (ARIA labels, semantic HTML)
- Implement responsive design with Tailwind CSS

### For Deployment

- CI/CD should run tests before deployment
- Use environment-based configuration
- Implement health checks for backend
- Enable monitoring and logging

## Skills and Helpers

This project uses reusable Claude Skills (see `.claude-template/skills/`):

- `architect.md` - System design decisions
- `psn-api.md` - PlayStation API integration patterns
- `dotnet-setup.md` - .NET project scaffolding
- `azure-deploy.md` - Azure Static Web App deployment

Load these with `/skill-name` or Claude automatically detects them.

## Development Workflow

1. **Feature Branch**: Create feature/fix branches from main
2. **Testing**: Write tests before implementation (TDD)
3. **Code Review**: All PRs reviewed for:
   - Code standards adherence
   - API integration correctness
   - Security implications (no secrets exposed)
   - Performance (especially API rate limits)
4. **Documentation**: Update relevant docs for architectural changes

## Key Constraints

- PlayStation API: 300 requests per 15 minutes
- Token refresh: Automatically handle token expiration (typically 60 min)
- Frontend: Must work offline with cached data
- Deployment: Automatic on merge to main branch

## Security Checklist

- [ ] No API keys in committed code
- [ ] npsso tokens handled securely
- [ ] HTTPS enforced for all external API calls
- [ ] CORS properly configured
- [ ] Rate limiting implemented client-side
- [ ] Input validation on all user inputs
- [ ] Logging does not expose sensitive data

## Next Steps for New Contributors

1. Read `ARCHITECTURE.md` for system overview
2. Follow `API-INTEGRATION.md` for PlayStation API details
3. Review `DEPLOYMENT.md` for local setup
4. Load relevant skills with `/skill` commands
