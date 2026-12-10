namespace BTB.Data.Contracts.Api.Responses;

/// <summary>
/// Contains version and download information for a release.
/// </summary>
public sealed class VersionInformationResponse
{
    /// <summary>
    /// The release version number.
    /// </summary>
    public string Version { get; set; } = string.Empty;

    /// <summary>
    /// The minimum version required for this release.
    /// </summary>
    public string MinVersion { get; set; } = string.Empty;

    /// <summary>
    /// The release date.
    /// </summary>
    public DateTime ReleaseDate { get; set; }

    /// <summary>
    /// The URL for downloading the release.
    /// </summary>
    public string DownloadUrl { get; set; } = string.Empty;
}
