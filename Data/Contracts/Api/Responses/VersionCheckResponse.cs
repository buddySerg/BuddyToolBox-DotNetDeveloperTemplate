namespace BTB.Data.Contracts.Api.Responses;

/// <summary>
/// Represents the result of a client version check, including update availability and download information.
/// </summary>
public sealed class VersionCheckResponse
{
    /// <summary>
    /// The latest version currently available.
    /// </summary>
    public string CurrentVersion { get; set; } = string.Empty;

    /// <summary>
    /// The version reported by the client.
    /// </summary>
    public string ClientVersion { get; set; } = string.Empty;

    /// <summary>
    /// Whether an update is available for the client.
    /// </summary>
    public bool UpdateAvailable { get; set; }

    /// <summary>
    /// Whether the client must install the update.
    /// </summary>
    public bool ForceUpdate { get; set; }

    /// <summary>
    /// The URL from which the update can be downloaded.
    /// </summary>
    public string DownloadUrl { get; set; } = string.Empty;
}