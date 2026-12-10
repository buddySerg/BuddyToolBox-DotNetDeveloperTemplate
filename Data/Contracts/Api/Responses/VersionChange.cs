using BTB.Core.Enums;

namespace BTB.Data.Contracts.Api.Responses;

/// <summary>
/// Represents a change included in a software release.
/// </summary>
public sealed class VersionChange
{
    /// <summary>
    /// The category of the change.
    /// </summary>
    public VersionChangeCategory Category { get; set; }

    /// <summary>
    /// The description of the change.
    /// </summary>
    public string Description { get; set; } = string.Empty;
}