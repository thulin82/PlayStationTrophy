namespace PlayStationTrophy.Models;

/// <summary>
/// Result pattern for operations that can succeed or fail.
/// Eliminates throwing exceptions for expected failures and makes error handling explicit.
/// </summary>
/// <typeparam name="T">The type of data returned on success.</typeparam>
public abstract record Result<T>
{
    /// <summary>
    /// Successful result containing data.
    /// </summary>
    public sealed record Success(T Data) : Result<T>;

    /// <summary>
    /// Failed result containing an error message.
    /// </summary>
    public sealed record Failure(string Error) : Result<T>;

    /// <summary>
    /// Creates a successful result.
    /// </summary>
    public static Result<T> Ok(T data) => new Success(data);

    /// <summary>
    /// Creates a failed result.
    /// </summary>
    public static Result<T> Fail(string error) => new Failure(error);

    /// <summary>
    /// Pattern-matches the result to execute different logic for success/failure.
    /// </summary>
    public TResult Match<TResult>(
        Func<T, TResult> onSuccess,
        Func<string, TResult> onFailure) =>
        this switch
        {
            Success success => onSuccess(success.Data),
            Failure failure => onFailure(failure.Error),
            _ => throw new InvalidOperationException("Unknown result type")
        };

    /// <summary>
    /// Executes different logic for success/failure (fire-and-forget).
    /// </summary>
    public void Match(
        Action<T> onSuccess,
        Action<string> onFailure)
    {
        if (this is Success success)
            onSuccess(success.Data);
        else if (this is Failure failure)
            onFailure(failure.Error);
    }
}
