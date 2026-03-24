# PlayStation API Integration

## API Overview

The PlayStation Trophies API v2 provides read-only access to trophy data for PlayStation users:

- PS3, PS4, PS Vita (via `npServiceName: "trophy"`)
- PS5, PC (via `npServiceName: "trophy2"`)

**Base URL**: `https://m.np.playstation.com/api/trophy/v1`

## Authentication

### OAuth2 Flow

1. **User Login** → Gets npsso token from https://ca.account.sony.com/api/v1/ssocookie
2. **npsso Exchange** → PlayStationAuthService exchanges for authorization code
3. **Token Request** → Uses code to obtain OAuth access token
4. **API Calls** → Include access token in `Authorization: Bearer {token}` header

### Token Management

- **Lifetime**: ~60 minutes
- **Refresh**: Re-authenticate with npsso (no refresh_token)
- **Security**: Never expose token in logs/frontend

```csharp
// Backend TokenService handles refresh automatically
var token = await authService.GetAccessTokenAsync(npssoToken);
// Token valid for next 60 minutes
```

## Core Endpoints

### 1. Get Trophy Titles

```
GET /users/{userId}/trophyTitles?limit=100&offset=0
```

**Response**:

```json
{
  "trophyTitles": [
    {
      "npServiceName": "trophy2",
      "npCommunicationId": "NPWR21575_00",
      "trophyTitleName": "Destiny 2",
      "trophyTitlePlatform": "PS5",
      "progress": 53,
      "earnedTrophies": {
        "bronze": 2,
        "silver": 3,
        "gold": 6,
        "platinum": 0
      }
    }
  ],
  "totalItemCount": 300
}
```

### 2. Get Trophy Details

```
GET /npCommunicationIds/{npCommunicationId}/trophyGroups/{trophyGroupId}/trophies
```

**Parameters**:

- `npCommunicationId`: Title ID (e.g., "NPWR21575_00")
- `trophyGroupId`: "all" for all groups, or "001", "002", etc.
- `npServiceName`: Required for PS3/PS4 ("trophy"), optional for PS5/PC ("trophy2")

**Response**:

```json
{
  "trophies": [
    {
      "trophyId": 0,
      "trophyType": "platinum",
      "trophyName": "Flawless Victory",
      "trophyDetail": "Obtain all trophies.",
      "trophyHidden": false,
      "trophyIconUrl": "https://...",
      "trophyProgressTargetValue": "10"
    }
  ],
  "totalItemCount": 46
}
```

### 3. Get Earned Trophies

```
GET /users/{userId}/npCommunicationIds/{npCommunicationId}/trophyGroups/{trophyGroupId}/trophies
```

**Response includes earned status**:

```json
{
  "trophies": [
    {
      "trophyId": 0,
      "earned": true,
      "earnedDateTime": "2020-11-20T23:53:13Z",
      "trophyRare": 1,
      "trophyEarnedRate": "8.0"
    }
  ]
}
```

### 4. Get Profile Summary

```
GET /users/{userId}/trophySummary
```

**Response**:

```json
{
  "accountId": "0000000000000000000",
  "trophyLevel": 437,
  "trophyPoint": 200430,
  "progress": 40,
  "tier": 5,
  "earnedTrophies": {
    "bronze": 6212,
    "silver": 1450,
    "gold": 525,
    "platinum": 55
  }
}
```

## Rate Limiting

- **Limit**: 300 requests per 15 minutes
- **Headers**: `X-RateLimit-Remaining`, `X-RateLimit-Next-Available`
- **Status Code**: 429 Too Many Requests

### Handling Rate Limits

```csharp
if (response.StatusCode == HttpStatusCode.TooManyRequests)
{
    var retryAfter = response.Headers.RetryAfter?.Delta ?? TimeSpan.FromMinutes(1);
    throw new PsnApiRateLimitException("Rate limit exceeded",
        DateTime.UtcNow.Add(retryAfter));
}
```

## Implementation Details

### Client Headers

Always include:

```
User-Agent: PlayStationTrophyViewer/1.0
Authorization: Bearer {access_token}
Accept: application/json
```

### Parsing Trophy Progress

PS5 titles may include progress tracking:

```json
{
  "trophyProgressTargetValue": "10",
  "progress": "7",
  "progressRate": 70
}
```

Indicates 7 of 10 steps completed (70%).

### Platform Detection

```csharp
var npServiceName = title.NpServiceName == "trophy"
    ? "trophy"      // PS3, PS4, PS Vita
    : "trophy2";    // PS5, PC
```

Include `npServiceName` parameter for legacy platforms.

## Error Handling

### Common Status Codes

| Code | Meaning      | Handling               |
| ---- | ------------ | ---------------------- |
| 200  | Success      | Parse response         |
| 400  | Bad Request  | Check parameters       |
| 401  | Unauthorized | Refresh token          |
| 403  | Forbidden    | User restricted access |
| 404  | Not Found    | Invalid user/title     |
| 429  | Rate Limit   | Wait, then retry       |
| 500+ | Server Error | Retry with backoff     |

### Retry Strategy

```csharp
var attempts = 0;
const int maxRetries = 3;

while (attempts < maxRetries)
{
    try
    {
        return await MakeRequest();
    }
    catch (PsnApiRateLimitException ex)
    {
        await Task.Delay(ex.NextAvailableTime ?? DateTime.UtcNow.AddMinutes(1));
        attempts++;
    }
}

throw new PsnApiException("Max retries exceeded");
```

## Caching Strategy

### Recommended Cache TTLs

| Endpoint        | TTL      | Reason               |
| --------------- | -------- | -------------------- |
| Trophy Titles   | 1 hour   | Rarely changes       |
| Trophy Details  | 24 hours | Static data          |
| Earned Status   | 30 min   | Changes when earning |
| Profile Summary | 1 hour   | Aggregated data      |

### Cache Keys

```csharp
// Pattern: {endpoint}_{userId}_{parameters}_{hash}
$"trophy_titles_{userId}_{limit}_{offset}"
$"trophy_details_{npCommId}_{groupId}"
$"earned_{userId}_{npCommId}_{groupId}"
```

## Pagination

APIs support limit/offset pagination:

```csharp
var limit = 100;    // Max 800
var offset = 0;     // Start position

// Response includes:
// - totalItemCount: 300
// - nextOffset: 100
// - previousOffset: (null or previous)
```

## Testing the API

### Manual Testing with PowerShell

```powershell
# Get token
$token = Get-PSNToken -npsso "your_npsso_token"

# Get trophy titles
$response = Invoke-RestMethod `
  -Uri "https://m.np.playstation.com/api/trophy/v1/users/me/trophyTitles" `
  -Headers @{ "Authorization" = "Bearer $token" }

$response.trophyTitles | Select -First 5
```

### C# Testing

```csharp
[Fact]
public async Task GetTrophyTitles_WithValidUser_ReturnsData()
{
    // Arrange
    var client = new PlayStationApiClient(_httpClient);

    // Act
    var result = await client.GetUserTrophyTitlesAsync("me");

    // Assert
    Assert.True(result.Success);
    Assert.NotEmpty(result.Data);
}
```

## Special Cases

### Hidden Trophies

Secret trophies have `trophyHidden: true`. Details only revealed after earning.

```json
{
  "trophyId": 45,
  "trophyHidden": true,
  "trophyName": "[Hidden]",
  "trophyDetail": "[Hidden]"
}
```

### Multiple Platform Titles

Some games available on multiple platforms with shared trophy set:

```json
{
  "trophyTitlePlatform": "PS5,PSPC"
}
```

### Trophy Groups

DLC or expansions create additional groups:

- `trophyGroupId: "default"` - Main trophies
- `trophyGroupId: "001"` - First DLC
- `trophyGroupId: "002"` - Second DLC, etc.

## Troubleshooting

### 401 Unauthorized

**Cause**: Invalid or expired token  
**Solution**: Refresh with new npsso token

###Invalid User ID
**Cause**: Wrong user ID format  
**Solution**: Use numeric ID or "me" for current user

### 429 Rate Limit

**Cause**: Too many requests  
**Solution**: Wait until X-RateLimit-Next-Available, implement caching

### Empty Trophy Lists

**Cause**: User hasn't launched title  
**Solution**: Title must be launched once for data to sync

## Resources

- [Official API Documentation](https://andshrew.github.io/PlayStation-Trophies/)
- [OAuth Implementation Guide](OAUTH.md) (in this repo)
- Test titles: Destiny 2 (NPWR21575_00), Astro's Playroom (NPWR20188_00)

---

See also:

- [ARCHITECTURE.md](ARCHITECTURE.md) - System design
- [CLAUDE.md](/CLAUDE.md) - Development with Claude
