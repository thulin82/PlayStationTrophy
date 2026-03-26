namespace PlayStationTrophy.Models;

/// <summary>
/// Represents a user's overall PlayStation trophy profile summary.
/// </summary>
public record TrophyProfileSummary
{
    /// <summary>
    /// PlayStation account ID.
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// User's trophy level (0-999+).
    /// </summary>
    public required int TrophyLevel { get; init; }

    /// <summary>
    /// Total trophy points earned across all games.
    /// </summary>
    public required int TrophyPoint { get; init; }

    /// <summary>
    /// Overall completion progress (0-100).
    /// </summary>
    public required int Progress { get; init; }

    /// <summary>
    /// Tier classification (1-5, or tier name).
    /// </summary>
    public int? Tier { get; init; }

    /// <summary>
    /// Total count of earned trophies by type.
    /// </summary>
    public required TrophyCounts EarnedTrophies { get; init; }

    /// <summary>
    /// Last update time of this summary.
    /// </summary>
    public DateTime LastUpdated { get; init; } = DateTime.UtcNow;
}

/// <summary>
/// Breakdown of earned trophies by type.
/// </summary>
public record TrophyCounts
{
    public int Bronze { get; init; }
    public int Silver { get; init; }
    public int Gold { get; init; }
    public int Platinum { get; init; }

    /// <summary>
    /// Total number of earned trophies.
    /// </summary>
    public int Total => Bronze + Silver + Gold + Platinum;
}
