namespace PlayStationTrophy.Models.Exceptions;

/// <summary>
/// Exception thrown when authentication with PlayStation Network fails.
/// This includes token exchange, refresh, or validation errors.
/// </summary>
public class PsnAuthenticationException : PsnException
{
    public PsnAuthenticationException(string message) : base(message)
    {
    }

    public PsnAuthenticationException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
