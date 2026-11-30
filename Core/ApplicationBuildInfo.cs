using System.Reflection;

namespace BTB.Core;

/// <summary>
/// Contains Build-Information and enabled Project-Features. 
/// See the *.csproj file for the Definition of the Build-Constants.
/// </summary>
public sealed record ApplicationBuildInfo
{
    #region Public Properties

    /// <summary>
    /// Gets a value indicating whether authentication was enabled at build time.
    /// </summary>
    public bool AuthenticationEnabled { get; } =
#if AUTHENTICATION
        true;
#else
        false;
#endif

    /// <summary>
    /// Gets the application informational version, or an empty string if it is not defined.
    /// </summary>
    public string ApplicationVersion { get; } =
        Assembly.GetEntryAssembly()?
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion?
            .Split('+')[0] ?? string.Empty;

    /// <summary>
    /// Gets the application copyright information, or an empty string if it is not defined.
    /// </summary>
    public string ApplicationCopyright { get; } =
        Assembly.GetEntryAssembly()?
            .GetCustomAttribute<AssemblyCopyrightAttribute>()?
            .Copyright ?? string.Empty;

    #endregion
}