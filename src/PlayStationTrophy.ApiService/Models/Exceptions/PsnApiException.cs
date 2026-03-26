namespace PlayStationTrophy.Models.Exceptions;

/// <summary>
/// Exception thrown when the PlayStation API returns an error response.
/// This includes invalid requests, server errors, and other API-level failures.
/// </summary>
public class PsnApiException : PsnException
{
    /// <summary>
    /// HTTP status code returned by the API.
    /// </summary>
    public int? StatusCode { get; init; }

    /// <summary>
    /// API error code (if provided).
    /// </summary>
    public string? ErrorCode { get; init; }

    public PsnApiException(string message) : base(message)
    {
    }

    public PsnApiException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
