namespace PlayStationTrophy.Models;

/// <summary>
/// Represents an individual trophy in a game title.
/// </summary>
public record Trophy
{
    /// <summary>
    /// Unique identifier for the trophy within the title.
    /// </summary>
    public required int TrophyId { get; init; }

    /// <summary>
    /// Trophy type (bronze, silver, gold, platinum).
    /// </summary>
    public required string TrophyType { get; init; }

    /// <summary>
    /// Display name of the trophy.
    /// </summary>
    public required string TrophyName { get; init; }

    /// <summary>
    /// Description/requirement for earning this trophy.
    /// </summary>
    public required string TrophyDetail { get; init; }

    /// <summary>
    /// Whether the trophy is hidden (revealed only after unlock).
    /// </summary>
    public bool TrophyHidden { get; init; }

    /// <summary>
    /// URL to the trophy's icon image.
    /// </summary>
    public string? TrophyIconUrl { get; init; }

    /// <summary>
    /// Progress value for trophy progression (if applicable).
    /// </summary>
    public string? TrophyProgressTargetValue { get; init; }

    /// <summary>
    /// Whether the user has earned this trophy.
    /// </summary>
    public bool Earned { get; init; }

    /// <summary>
    /// Timestamp when the user earned this trophy (null if not earned).
    /// </summary>
    public DateTime? EarnedDateTime { get; init; }

    /// <summary>
    /// Rarity of the trophy (1-100, where 100 is most common).
    /// </summary>
    public int? TrophyRare { get; init; }

    /// <summary>
    /// Percentage of players who have earned this trophy.
    /// </summary>
    public double? TrophyEarnedRate { get; init; }
}
