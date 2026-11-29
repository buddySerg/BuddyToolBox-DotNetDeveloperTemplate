using System.Reflection;

namespace BTB.Core.Base;

/// <summary>
/// Contains Build-Information and enabled Project-Features. 
/// See the *.csproj file for the Definition of the Build-Constants.
/// </summary>
public sealed record ApplicationBuildInfo
{
    public bool AuthenticationEnabled { get; } =
#if AUTHENTICATION
        true;
#else
        false;
#endif

    public string ApplicationVersion { get; } =
        Assembly.GetEntryAssembly()?
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion?
            .Split('+')[0] ?? "Unknown";

    public string ApplicationCopyright { get; } =
        Assembly.GetEntryAssembly()?
            .GetCustomAttribute<AssemblyCopyrightAttribute>()?
            .Copyright
            ?? string.Empty;
}