namespace BTB.Data.Contracts.Api.Responses;

/// <summary>
/// Represents the latest release and its changes.
/// </summary>
public sealed class VersionLatestReleaseResponse
{
    /// <summary>
    /// The release version.
    /// </summary>
    public string Version { get; set; } = string.Empty;

    /// <summary>
    /// The release date.
    /// </summary>
    public DateTime ReleaseDate { get; set; }

    /// <summary>
    /// The changes included in the release.
    /// </summary>
    public List<VersionChange> Changes { get; set; } = new List<VersionChange>();
}