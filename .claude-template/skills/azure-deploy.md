# Azure Static Web App Deployment

This skill covers setting up CI/CD with GitHub Actions for Azure Static Web Apps.

## Architecture

The application uses a split deployment model:

- **Frontend**: Azure Static Web App (Blazor WASM or Vite app)
- **Backend API**: Azure Container Instance or App Service
- **Data**: Optional SQL Database or Cosmos DB
- **Cache**: Azure Cache for Redis

## Prerequisites

1. Azure subscription
2. GitHub repository
3. Azure CLI installed locally
4. Service Principal credentials

## GitHub Actions CI/CD Workflow

### Setup Service Principal

```bash
# Login to Azure
az login

# Create service principal
az ad sp create-for-rbac --name "StaticWebAppDeployer" \
  --role "Owner" \
  --scopes /subscriptions/{subscription-id}

# Copy the output JSON
```

Add as GitHub secret: `AZURE_CREDENTIALS`

### Workflow File

Create `.github/workflows/deploy.yml`:

```yaml
name: Deploy to Azure

on:
  push:
    branches:
      - main
  pull_request:
    branches:
      - main

env:
  DOTNET_VERSION: "8.0.x"
  NODE_VERSION: "20.x"

jobs:
  build-and-test:
    runs-on: ubuntu-latest

    steps:
      - uses: actions/checkout@v4

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}

      - name: Restore dependencies
        run: dotnet restore

      - name: Build backend
        run: dotnet build --configuration Release --no-restore

      - name: Run tests
        run: dotnet test --configuration Release --no-build --verbosity normal

      - name: Setup Node
        uses: actions/setup-node@v4
        with:
          node-version: ${{ env.NODE_VERSION }}

      - name: Install frontend deps
        run: npm ci --prefix ./src/Frontend

      - name: Build frontend
        run: npm run build --prefix ./src/Frontend

      - name: Publish backend
        run: dotnet publish -c Release -o ./publish

  deploy:
    needs: build-and-test
    runs-on: ubuntu-latest
    if: github.event_name == 'push' && github.ref == 'refs/heads/main'

    steps:
      - uses: actions/checkout@v4

      - name: Login to Azure
        uses: azure/login@v2
        with:
          creds: ${{ secrets.AZURE_CREDENTIALS }}

      - name: Deploy to Static Web App
        uses: Azure/static-web-apps-deploy@v1
        with:
          azure_static_web_apps_api_token: ${{ secrets.AZURE_STATIC_WEB_APPS_API_TOKEN }}
          repo_token: ${{ secrets.GITHUB_TOKEN }}
          action: "upload"
          app_location: "./src/Frontend/dist"
          api_location: "./publish"
          output_location: "dist"

      - name: Create deployment status
        if: always()
        uses: actions/github-script@v7
        with:
          script: |
            github.rest.repos.createDeployment({
              owner: context.repo.owner,
              repo: context.repo.repo,
              ref: context.ref,
              environment: 'production',
              auto_merge: false
            })
```

## Local Azure Static Web Apps Emulation

### Install Azure Functions Core Tools

```bash
# Windows with chocolatey
choco install azure-functions-core-tools-4

# macOS
brew tap azure/azure
brew install azure-functions-core-tools@4

# Linux
curl https://packages.microsoft.com/keys/microsoft.asc | gpg --dearmor > microsoft.gpg
sudo cp microsoft.gpg /etc/apt/trusted.gpg.d/
```

### Run Locally

```bash
# Start the static web app emulator
swa start http://localhost:3000 --api http://localhost:7071

# In separate terminal, start backend
func start --csharp

# Frontend runs on port 3000, API on port 7071
```

## Configuration & Environment Variables

### appsettings.Production.json

```json
{
  "PlayStationApi": {
    "BaseUrl": "https://m.np.playstation.com/api/trophy/v1",
    "ClientId": "{SECURE}"
  },
  "Azure": {
    "RedisConnection": "@Microsoft.KeyVault(SecretUri=https://vault.azure.net/secrets/RedisConnection/)",
    "DatabaseConnection": "@Microsoft.KeyVault(SecretUri=...)"
  }
}
```

### Using Azure Key Vault

```csharp
// Program.cs
var builder = WebApplicationBuilder.CreateBuilder(args);

var keyVaultUrl = new Uri(builder.Configuration["Azure:KeyVaultUri"]);
var credential = new DefaultAzureCredential();
builder.Configuration.AddAzureKeyVault(keyVaultUrl, credential);
```

## Monitoring & Logging

### Application Insights Integration

```csharp
builder.Services.AddApplicationInsightsTelemetry();
builder.Logging.AddApplicationInsights();

// Configure sampling
builder.Services.Configure<ApplicationInsightsServiceOptions>(options =>
{
    options.InstrumentationKey = builder.Configuration["APPINSIGHTS_INSTRUMENTATIONKEY"];
});
```

### Health Checks

```csharp
builder.Services.AddHealthChecks()
    .AddCheck("psn-api", async () =>
    {
        try
        {
            var response = await client.GetAsync("https://m.np.playstation.com/api/trophy/v1/users/me/trophySummary");
            return response.IsSuccessStatusCode ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy();
        }
        catch { return HealthCheckResult.Unhealthy(); }
    })
    .AddRedis(builder.Configuration["Caching:RedisConnection"]);

app.MapHealthChecks("/health");
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
```

## Troubleshooting

### Common Issues

1. **API CORS errors**: Update CORS policy in `Program.cs` with frontend domain
2. **Function timeout**: Increase duration limit in `host.json` (max 60 minutes)
3. **Cold start delays**: Use premium tier or keep-alive pings
4. **Token expiration**: Implement automatic refresh in API

### Logging Issues

```csharp
var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation($"Application starting, Environment: {app.Environment.EnvironmentName}");
```

Check logs in Azure Portal > Static Web App > Log Stream

## Commands for Claude Help

Ask for:

- "Set up GitHub Actions for [specific workflow]"
- "How do I configure [Azure service] for this project?"
- "Create a health check for [component]"
- "Help with CORS, HTTPS, and security headers for Static Web App"
- "How to implement zero-downtime deployment?"
