using System.IO;

namespace BTB.Core
{
    /// <summary>
    /// Provides application-specific paths for local, user, common, and log data.
    /// </summary>
    public static class ApplicationEnvironment
    {
        public static string LocalDataDirectory => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), ApplicationBuildInfo.ApplicationFolderName);

        public static string UserDataDirectory => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ApplicationBuildInfo.ApplicationFolderName);

        public static string CommonDataDirectory => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), ApplicationBuildInfo.ApplicationFolderName);

        public static string LogFile => Path.Combine(CommonDataDirectory, "startup-.log");

        public static string UserSettingsFile => Path.Combine(UserDataDirectory, "settings.user.json");

        /// <summary>
        /// Creates the local data, user data, and common data directories.
        /// </summary>
        public static void EnsureDirectories()
        {
            try
            {
                Directory.CreateDirectory(LocalDataDirectory);
                Directory.CreateDirectory(UserDataDirectory);
                Directory.CreateDirectory(CommonDataDirectory);
            }
            catch (Exception ex)
            {
                throw new IOException("Failed to create application directories.", ex);
            }
        }
    }
}
