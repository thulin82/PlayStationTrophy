namespace PlayStationTrophy.Models;

/// <summary>
/// Represents a PlayStation game/title with trophy information.
/// </summary>
public record TrophyTitle
{
    /// <summary>
    /// PlayStation service name ("trophy" for PS3/PS4, "trophy2" for PS5/PC).
    /// </summary>
    public required string NpServiceName { get; init; }

    /// <summary>
    /// Unique identifier for the title (e.g., "NPWR21575_00").
    /// </summary>
    public required string NpCommunicationId { get; init; }

    /// <summary>
    /// Display name of the game title.
    /// </summary>
    public required string TrophyTitleName { get; init; }

    /// <summary>
    /// Platform (PS3, PS4, PS Vita, PS5, PC).
    /// </summary>
    public required string TrophyTitlePlatform { get; init; }

    /// <summary>
    /// User's completion progress (0-100).
    /// </summary>
    public required int Progress { get; init; }

    /// <summary>
    /// Count of earned trophies by type.
    /// </summary>
    public required EarnedTrophyCounts EarnedTrophies { get; init; }

    /// <summary>
    /// URL to the title's icon image.
    /// </summary>
    public string? IconUrl { get; init; }

    /// <summary>
    /// Timestamp of when the title was last played.
    /// </summary>
    public DateTime? LastPlayTime { get; init; }
}

/// <summary>
/// Count of earned trophies by type.
/// </summary>
public record EarnedTrophyCounts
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
