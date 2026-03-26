namespace PlayStationTrophy.Models.Exceptions;

/// <summary>
/// Exception thrown when the PlayStation API rate limit (300 requests per 15 minutes) is exceeded.
/// </summary>
public class PsnApiRateLimitException : PsnException
{
    /// <summary>
    /// Timestamp when the rate limit will be reset.
    /// </summary>
    public DateTime? ResetTime { get; init; }

    /// <summary>
    /// Number of remaining requests allowed.
    /// </summary>
    public int? RemainingRequests { get; init; }

    public PsnApiRateLimitException(string message) : base(message)
    {
    }

    public PsnApiRateLimitException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
