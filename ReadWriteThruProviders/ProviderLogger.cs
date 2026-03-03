using System;
using System.IO;

namespace Alachisoft.NCache.Samples.BackingSource
{
    public static class ProviderLogger
    {
        private static readonly string LogPath;

        static ProviderLogger()
        {
            try
            {
                string directory = @"C:\NCacheLogs";
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                LogPath = Path.Combine(directory, "Providers.log");
            }
            catch
            {
                // Fallback to temp directory if C:\NCacheLogs is not accessible
                LogPath = Path.Combine(Path.GetTempPath(), "NCacheProviders.log");
            }
        }

        public static void Log(string message)
        {
            try
            {
                string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} - {message}{Environment.NewLine}";
                File.AppendAllText(LogPath, logEntry);
            }
            catch
            {
                // Ignore logging errors to prevent provider crashes
            }
        }

        public static void LogError(string message, Exception ex)
        {
            Log($"ERROR: {message}. Exception: {ex}");
        }
    }
}
