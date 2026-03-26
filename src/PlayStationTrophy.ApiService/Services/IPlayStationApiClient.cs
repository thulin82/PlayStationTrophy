using PlayStationTrophy.Models;
using PlayStationTrophy.Models.Exceptions;

namespace PlayStationTrophy.Services;

/// <summary>
/// Client for communicating with the PlayStation Trophies API v2.
/// Handles HTTP requests, rate limiting, and error handling.
/// </summary>
public interface IPlayStationApiClient
{
    /// <summary>
    /// Retrieves all trophy titles for a user.
    /// API Endpoint: GET /users/{userId}/trophyTitles
    /// Rate Limit: 300 requests per 15 minutes
    /// </summary>
    /// <param name="accessToken">Valid PlayStation OAuth2 access token.</param>
    /// <param name="userId">The user's account ID.</param>
    /// <param name="limit">Max titles to return.</param>
    /// <param name="offset">Pagination offset.</param>
    /// <returns>List of trophy titles.</returns>
    /// <exception cref="PsnAuthenticationException">Thrown if token is invalid.</exception>
    /// <exception cref="PsnApiRateLimitException">Thrown if rate limit exceeded.</exception>
    /// <exception cref="PsnApiException">Thrown for other API errors.</exception>
    Task<IEnumerable<TrophyTitle>> GetTrophyTitlesAsync(
        string accessToken,
        string userId,
        int limit,
        int offset);

    /// <summary>
    /// Retrieves trophy details for a specific title and group.
    /// API Endpoint: GET /npCommunicationIds/{npCommunicationId}/trophyGroups/{trophyGroupId}/trophies
    /// </summary>
    /// <param name="accessToken">Valid PlayStation OAuth2 access token.</param>
    /// <param name="npCommunicationId">The title ID.</param>
    /// <param name="trophyGroupId">"all" for all groups or specific group ID.</param>
    /// <param name="npServiceName">"trophy" for PS3/PS4, "trophy2" for PS5/PC.</param>
    /// <returns>List of trophies.</returns>
    /// <exception cref="PsnApiException">Thrown for API errors.</exception>
    Task<IEnumerable<Trophy>> GetTrophyDetailsAsync(
        string accessToken,
        string npCommunicationId,
        string trophyGroupId,
        string npServiceName);

    /// <summary>
    /// Retrieves earned trophies for a specific title and group.
    /// API Endpoint: GET /users/{userId}/npCommunicationIds/{npCommunicationId}/trophyGroups/{trophyGroupId}/trophies
    /// </summary>
    /// <param name="accessToken">Valid PlayStation OAuth2 access token.</param>
    /// <param name="userId">The user's account ID.</param>
    /// <param name="npCommunicationId">The title ID.</param>
    /// <param name="trophyGroupId">"all" for all groups or specific group ID.</param>
    /// <param name="npServiceName">"trophy" for PS3/PS4, "trophy2" for PS5/PC.</param>
    /// <returns>List of trophies with earned status.</returns>
    Task<IEnumerable<Trophy>> GetEarnedTrophiesAsync(
        string accessToken,
        string userId,
        string npCommunicationId,
        string trophyGroupId,
        string npServiceName);

    /// <summary>
    /// Retrieves the user's trophy profile summary.
    /// API Endpoint: GET /users/{userId}/trophySummary
    /// </summary>
    /// <param name="accessToken">Valid PlayStation OAuth2 access token.</param>
    /// <param name="userId">The user's account ID.</param>
    /// <returns>Trophy profile summary.</returns>
    Task<TrophyProfileSummary> GetProfileSummaryAsync(string accessToken, string userId);
}
