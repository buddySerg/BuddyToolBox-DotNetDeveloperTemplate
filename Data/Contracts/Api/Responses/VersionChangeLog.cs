namespace BTB.Data.Contracts.Api.Responses;

/// <summary>
/// Represents the change log for a software release.
/// </summary>
public sealed class VersionChangeLog
{
    /// <summary>
    /// The release version.
    /// </summary>
    public string Version { get; set; } = string.Empty;

    /// <summary>
    /// The date of the release.
    /// </summary>
    public DateTime ReleaseDate { get; set; }

    /// <summary>
    /// The changes included in the release.
    /// </summary>
    public List<VersionChange> Changes { get; set; } = new List<VersionChange>();
}