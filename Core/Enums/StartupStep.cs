namespace BTB.Core.Enums;

public enum StartupStep
{
    InitialisingApplication,
    UpdatingDatabase,
    StartingApplication,
    StartingServices,
    LoadingSettings,
    ApplyingLanguage,
    ApplyingTheme,
    LoadingUsers
}