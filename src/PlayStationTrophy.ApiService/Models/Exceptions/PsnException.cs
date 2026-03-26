namespace PlayStationTrophy.Models.Exceptions;

/// <summary>
/// Base exception for all PlayStation Network-related errors.
/// </summary>
public class PsnException : Exception
{
    public PsnException(string message) : base(message)
    {
    }

    public PsnException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
