# PlayStation API Integration

This skill documents how to integrate with PlayStation Trophies API v2 in C#.

## Authentication Flow

### Step 1: Obtain NPSSO Token

Users must provide their npsso token from https://ca.account.sony.com/api/v1/ssocookie after logging into PlayStation Store.

### Step 2: Exchange for Access Token

Exchange npsso for OAuth access token:

```csharp
public class PlayStationAuthService
{
    private const string AuthUrl = "https://ca.account.sony.com/api/authz/v3/oauth/authorize";
    private const string TokenUrl = "https://ca.account.sony.com/api/authz/v3/oauth/token";
    private const string ClientId = "09515159-7237-4370-9b40-3806e67c0891";
    private const string ClientSecret = "ucPjka5tnB2Kqs5P"; // From PSN mobile app
    private const string RedirectUri = "com.scee.psxandroid.scecompcall://redirect";

    public async Task<string> GetAccessTokenAsync(string npssoToken)
    {
        using var httpClient = new HttpClient();

        // Step 1: Get authorization code
        var authParams = new Dictionary<string, string>
        {
            ["access_type"] = "offline",
            ["client_id"] = ClientId,
            ["response_type"] = "code",
            ["scope"] = "psn:mobile.v2.core psn:clientapp",
            ["redirect_uri"] = RedirectUri
        };

        var request = new HttpRequestMessage(HttpMethod.Get,
            $"{AuthUrl}?{string.Join("&", authParams.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}"))}");

        request.Headers.Add("Cookie", $"npsso={npssoToken}");

        try
        {
            var response = await httpClient.SendAsync(request,
                HttpCompletionOption.ResponseHeadersRead);

            if (!response.IsSuccessStatusCode)
                throw new PsnAuthenticationException("Failed to get auth code");

            // Extract code from redirect location
            var location = response.Headers.Location?.Query;
            var code = ExtractCodeFromQuery(location);

            // Step 2: Exchange code for access token
            var tokenBody = new Dictionary<string, string>
            {
                ["code"] = code,
                ["redirect_uri"] = RedirectUri,
                ["grant_type"] = "authorization_code",
                ["token_format"] = "jwt"
            };

            var tokenRequest = new HttpRequestMessage(HttpMethod.Post, TokenUrl)
            {
                Content = new FormUrlEncodedContent(tokenBody)
            };

            var basicAuth = Convert.ToBase64String(
                Encoding.ASCII.GetBytes($"{ClientId}:{ClientSecret}"));
            tokenRequest.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", basicAuth);

            var tokenResponse = await httpClient.SendAsync(tokenRequest);
            var tokenJson = await tokenResponse.Content.ReadAsStringAsync();
            var tokenData = JsonSerializer.Deserialize<JsonElement>(tokenJson);

            return tokenData.GetProperty("access_token").GetString() ??
                throw new PsnAuthenticationException("No token in response");
        }
        catch (Exception ex)
        {
            throw new PsnAuthenticationException("Authentication failed", ex);
        }
    }

    private string ExtractCodeFromQuery(string? query)
    {
        if (string.IsNullOrEmpty(query))
            throw new PsnAuthenticationException("No auth code in response");

        var match = System.Text.RegularExpressions.Regex.Match(query, @"code=([^&]+)");
        return match.Success ? match.Groups[1].Value :
            throw new PsnAuthenticationException("Invalid auth response");
    }
}
```

## API Client Implementation

```csharp
public interface IPlayStationApiClient
{
    Task<TrophyTitlesResponse> GetUserTrophy Titles<string userId, int limit = 100, int offset = 0);
    Task<TrophyDetailsResponse> GetTrophy Details(string npCommunicationId, string trophyGroupId = "all");
    Task<UserTrophiesResponse> GetEarnedTrophies(string userId, string npCommunicationId, string trophyGroupId = "all");
}

public class PlayStationApiClient : IPlayStationApiClient
{
    private const string BaseUrl = "https://m.np.playstation.com/api/trophy/v1";
    private readonly HttpClient _httpClient;
    private readonly ILogger<PlayStationApiClient> _logger;

    public PlayStationApiClient(HttpClient httpClient, ILogger<PlayStationApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<TrophyTitlesResponse> GetUserTrophyTitlesAsync(
        string userId, int limit = 100, int offset = 0)
    {
        try
        {
            var url = $"{BaseUrl}/users/{userId}/trophyTitles?limit={limit}&offset={offset}";
            var response = await _httpClient.GetAsync(url);

            if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                throw new PsnApiRateLimitException(response.Headers.GetValues("X-RateLimit-Next-Available").FirstOrDefault());

            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<TrophyTitlesResponse>(json)
                ?? throw new PsnApiException("Invalid response format");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "PlayStation API request failed");
            throw new PsnApiException("API request failed", ex);
        }
    }
}
```

## DTOs for Responses

```csharp
// Main response structures matching API v2 format
public record TrophyTitlesResponse(
    List<TrophyTitle> trophyTitles,
    int totalItemCount,
    int? nextOffset = null,
    int? previousOffset = null
);

public record TrophyTitle(
    string npServiceName,
    string npCommunicationId,
    string trophySetVersion,
    string trophyTitleName,
    string trophyTitleIconUrl,
    string trophyTitlePlatform,
    bool hasTrophyGroups,
    DefinedTrophies definedTrophies,
    int progress,
    EarnedTrophies earnedTrophies,
    bool hiddenFlag,
    DateTime lastUpdatedDateTime
);

public record DefinedTrophies(int bronze, int silver, int gold, int platinum);
public record EarnedTrophies(int bronze, int silver, int gold, int platinum);
```

## Important Details

### Platform Detection

- PS3, PS4, PS Vita: Use `npServiceName: "trophy"`
- PS5, PC: Use `npServiceName: "trophy2"`

### Rate Limiting

- 300 requests per 15 minutes
- Implement exponential backoff with jitter
- Cache aggressively to reduce API calls

### Token Expiration

- Access tokens valid ~60 minutes
- Implement automatic refresh with new npsso
- Store safely (never in logs or client-side)

## Common Queries

When asking Claude about PlayStation API integration:

- "How do I handle rate limiting?"
- "Should I cache trophy data? For how long?"
- "How do I properly refresh expired tokens?"
- "What's the best way to parse trophy progress?"
