using PlayStationTrophy.Models.Exceptions;

namespace PlayStationTrophy.Services;

/// <summary>
/// Service for handling PlayStation Network authentication.
/// Manages OAuth2 token exchange, refresh, and validation.
/// </summary>
public interface IPlayStationAuthService
{
    /// <summary>
    /// Exchanges an npsso token for a PlayStation OAuth2 access token.
    /// </summary>
    /// <param name="npssoToken">The npsso token from PlayStation login session.</param>
    /// <returns>The OAuth2 access token valid for ~60 minutes.</returns>
    /// <exception cref="PsnAuthenticationException">Thrown if token exchange fails.</exception>
    Task<string> GetAccessTokenAsync(string npssoToken);

    /// <summary>
    /// Validates whether an access token is still valid.
    /// </summary>
    /// <param name="accessToken">The access token to validate.</param>
    /// <returns>True if token is valid; false if expired or invalid.</returns>
    Task<bool> ValidateAccessTokenAsync(string accessToken);

    /// <summary>
    /// Gets the current user ID associated with an access token.
    /// </summary>
    /// <param name="accessToken">The access token.</param>
    /// <returns>The user ID (account ID) for the token owner.</returns>
    /// <exception cref="PsnAuthenticationException">Thrown if token is invalid.</exception>
    Task<string> GetUserIdAsync(string accessToken);
}
