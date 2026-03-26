using PlayStationTrophy.Models;

namespace PlayStationTrophy.Services;

/// <summary>
/// Service for retrieving and managing PlayStation trophy data with intelligent caching.
/// </summary>
public interface ITrophyService
{
    /// <summary>
    /// Gets all trophy titles for a user with caching.
    /// Cache TTL: 1 hour
    /// </summary>
    /// <param name="accessToken">Valid PlayStation OAuth2 access token.</param>
    /// <param name="userId">The user's account ID or "me" for current user.</param>
    /// <param name="limit">Max titles to return (default 100).</param>
    /// <param name="offset">Pagination offset (default 0).</param>
    /// <returns>Result containing trophy titles or error message.</returns>
    Task<Result<IEnumerable<TrophyTitle>>> GetUserTrophyTitlesAsync(
        string accessToken,
        string userId,
        int limit = 100,
        int offset = 0);

    /// <summary>
    /// Gets detailed trophy information for a specific title with caching.
    /// Cache TTL: 24 hours
    /// </summary>
    /// <param name="accessToken">Valid PlayStation OAuth2 access token.</param>
    /// <param name="userId">The user's account ID or "me" for current user.</param>
    /// <param name="npCommunicationId">The title ID (e.g., "NPWR21575_00").</param>
    /// <param name="trophyGroupId">"all" for all groups, or specific group ID.</param>
    /// <returns>Result containing trophies or error message.</returns>
    Task<Result<IEnumerable<Trophy>>> GetUserTrophiesAsync(
        string accessToken,
        string userId,
        string npCommunicationId,
        string trophyGroupId = "all");

    /// <summary>
    /// Gets a user's trophy profile summary with caching.
    /// Cache TTL: 1 hour
    /// </summary>
    /// <param name="accessToken">Valid PlayStation OAuth2 access token.</param>
    /// <param name="userId">The user's account ID or "me" for current user.</param>
    /// <returns>Result containing profile summary or error message.</returns>
    Task<Result<TrophyProfileSummary>> GetProfileSummaryAsync(string accessToken, string userId);

    /// <summary>
    /// Invalidates all cached data for a user (useful after actions like unlocking trophies).
    /// </summary>
    /// <param name="userId">The user's account ID.</param>
    Task InvalidateCacheAsync(string userId);
}
