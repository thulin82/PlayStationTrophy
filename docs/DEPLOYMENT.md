# Deployment Guide

## Developer Setup

### Prerequisites

- .NET 10 SDK ([download](https://dotnet.microsoft.com/en-us/download/dotnet/10.0))
- Node.js 20+ ([download](https://nodejs.org/))
- Git
- VS Code or Visual Studio
- Redis (optional, for caching)

### Initial Setup

```bash
# Clone repository
git clone <repo-url>
cd psn

# Restore .NET dependencies
cd src/Backend
dotnet restore

# Build solution
dotnet build

# Run tests
dotnet test PSN.Api.Tests
```

### Running Locally

#### Backend API

```bash
cd src/Backend/PSN.Api
dotnet run

# API runs on: https://localhost:7071
# Scalar API docs: https://localhost:7071/scalar/v1
```

#### Frontend (Blazor)

```bash
cd src/Frontend/blazor-app
dotnet run

# Frontend runs on: https://localhost:7072
```

#### Frontend (Vite)

```bash
cd src/Frontend/vite-app
npm install
npm run dev

# Frontend runs on: http://localhost:5173
```

## Configuration

### appsettings.json (Backend)

Edit `src/Backend/PSN.Api/appsettings.json`:

```json
{
  "Caching": {
    "Enabled": true,
    "RedisConnection": "localhost:6379"
  },
  "Cors": {
    "AllowedOrigins": "http://localhost:3000;http://localhost:5173"
  }
}
```

### Environment Variables

```bash
# For sensitive data (never commit)
export REDIS_CONNECTION="redis-prod.redis.cache.windows.net:6379"
export APPINSIGHTS_INSTRUMENTATIONKEY="..."
```

## Testing

### Run Unit Tests

```bash
cd src/Backend
dotnet test PSN.Api.Tests --verbosity detailed
```

### Test Coverage

```bash
dotnet test /p:CollectCoverage=true /p:CoverageFormat=opencover
```

## Production Deployment

### Prerequisites

- Azure subscription
- Azure CLI installed
- GitHub repository with commit access
- Service Principal credentials

### Step 1: Create Azure Resources

```bash
# Set variables
RESOURCE_GROUP="psn-resources"
APP_NAME="psn-trophy-app"
LOCATION="westeurope"

# Create resource group
az group create --name $RESOURCE_GROUP --location $LOCATION

# Create Static Web App
az staticwebapp create \
  --name $APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --source https://github.com/<username>/<repo> \
  --location $LOCATION \
  --branch main \
  --token <github-token>
```

### Step 2: Create Supporting Services

#### API Container Instance

```bash
# Create Container Registry
az acr create --resource-group $RESOURCE_GROUP \
  --name psntrophyacr --sku Basic

# Build and push container
az acr build --registry psntrophyacr \
  --image psn-api:latest ./src/Backend

# Create Container Instance
az container create \
  --resource-group $RESOURCE_GROUP \
  --name psn-api \
  --image psntrophyacr.azurecr.io/psn-api:latest \
  --cpu 1 --memory 1 \
  --ports 80 443 \
  --dns-name-label psn-api
```

#### Redis Cache

```bash
az redis create --resource-group $RESOURCE_GROUP \
  --name psn-cache \
  --location $LOCATION \
  --sku Basic --vm-size c0 \
  --enable-non-ssl-port false
```

### Step 3: Configure CI/CD

Create `.github/workflows/deploy.yml`:

```yaml
name: Deploy to Azure

on:
  push:
    branches: [main]
  pull_request:
    branches: [main]

jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3

      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: "10.0.x"

      - name: Restore
        run: dotnet restore src/Backend

      - name: Build
        run: dotnet build --configuration Release src/Backend

      - name: Test
        run: dotnet test src/Backend --configuration Release --no-build

      - name: Publish API
        run: dotnet publish src/Backend/PSN.Api -c Release -o ./api

      - name: Setup Node
        uses: actions/setup-node@v3
        with:
          node-version: "20"

      - name: Build Frontend
        run: |
          cd src/Frontend/blazor-app || cd src/Frontend/vite-app
          npm install
          npm run build

  deploy:
    needs: build
    runs-on: ubuntu-latest
    if: github.event_name == 'push' && github.ref == 'refs/heads/main'

    steps:
      - uses: actions/checkout@v3

      - name: Deploy to Static Web App
        uses: Azure/static-web-apps-deploy@v1
        with:
          azure_static_web_apps_api_token: ${{ secrets.AZURE_STATIC_WEB_APPS_API_TOKEN }}
          repo_token: ${{ secrets.GITHUB_TOKEN }}
          action: "upload"
          app_location: "./src/Frontend/dist"
          api_location: "./api"
          output_location: "dist"
```

### Step 4: Configure GitHub Secrets

Add to GitHub repository secrets:

```
AZURE_STATIC_WEB_APPS_API_TOKEN: <token-from-azure>
AZURE_CREDENTIALS: <service-principal-json>
REDIS_CONNECTION: <redis-connection-string>
APPINSIGHTS_INSTRUMENTATIONKEY: <insights-key>
```

## Monitoring

### Application Insights

Enable in `Program.cs`:

```csharp
builder.Services.AddApplicationInsightsTelemetry();
```

View metrics in Azure Portal > Application Insights.

### Health Checks

```bash
# API health
curl https://psn-api.azurewebsites.net/health

# Detailed health
curl https://psn-api.azurewebsites.net/health/live
```

### Logs

```bash
# View API logs
az webapp log tail --name psn-api --resource-group $RESOURCE_GROUP

# View Static Web App logs
az staticwebapp logs
```

## Scaling

### Vertical Scaling

Increase container resources:

```bash
az container update --resource-group $RESOURCE_GROUP \
  --name psn-api \
  --cpu 2 --memory 2
```

### Horizontal Scaling

For multiple instances, use App Service Plan instead of Container Instance:

```bash
az appservice plan create --name psn-plan \
  --resource-group $RESOURCE_GROUP \
  --sku S1 --is-linux

az webapp create --resource-group $RESOURCE_GROUP \
  --plan psn-plan --name psn-api \
  --runtime "DOTNET|10"
```

## Updating Deployment

### Via GitHub

Push to `main` branch - CI/CD automatically deploys

### Manual via Azure CLI

```bash
# Deploy static web app
az staticwebapp environment connect --name $APP_NAME \
  --resource-group $RESOURCE_GROUP --branch main

# Deploy container update
az acr build --registry psntrophyacr \
  --image psn-api:latest ./src/Backend

# Restart container
az container restart --resource-group $RESOURCE_GROUP --name psn-api
```

## Troubleshooting

### Build Fails

```bash
# Check .NET version compatibility
dotnet --version

# Clear build artifacts
rm -rf src/Backend/bin src/Backend/obj

# Rebuild
dotnet build src/Backend
```

### API Won't Start

```bash
# Check configuration
cat appsettings.json | grep -E "Caching|Cors"

# Verify Redis connection
redis-cli ping

# Check logs
az container logs --resource-group $RESOURCE_GROUP --name psn-api
```

### Frontend Shows Blank Page

```bash
# Check browser console for errors
# Verify API URLs in appsettings
# Check CORS configuration
# Verify Static Web App is configured correctly
```

### Rate Limiting Errors

```bash
# Verify not exceeding 300 requests/15 min
# Check caching is working
# Review Redis connection status
```

## Backup & Disaster Recovery

### Database Backup (if using SQL)

```bash
az sql db export --admin-login-password <password> \
  --admin-user azureuser \
  --storage-key-type SharedAccessKey \
  --storage-uri <backup-container-uri>
```

### Configuration Backup

```bash
# Export appsettings
az appservice config appsettings list \
  --name psn-api --resource-group $RESOURCE_GROUP
```

## Security Checklist

- [ ] No secrets in appsettings.json (use Key Vault)
- [ ] HTTPS enforced (A+ SSL rating)
- [ ] CORS whitelist configured
- [ ] Health checks responding
- [ ] Logs don't expose sensitive data
- [ ] API keys rotated regularly
- [ ] Backups configured
- [ ] Monitoring alerts configured

---

See also:

- [ARCHITECTURE.md](ARCHITECTURE.md) - System design
- [API-INTEGRATION.md](API-INTEGRATION.md) - API details
- [Azure Static Web Apps Documentation](https://docs.microsoft.com/en-us/azure/static-web-apps/)
