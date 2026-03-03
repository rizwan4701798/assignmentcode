using System;
using System.IO;

namespace LoaderAndRefresher
{
    public static class LoaderLogger
    {
        private static readonly string LogPath;

        static LoaderLogger()
        {
            try
            {
                string directory = @"C:\NCacheLogs";
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                LogPath = Path.Combine(directory, "LoaderRefresher.log");
            }
            catch
            {
                LogPath = Path.Combine(Path.GetTempPath(), "NCacheLoaderRefresher.log");
            }
        }

        public static void Log(string message)
        {
            try
            {
                string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} - {message}{Environment.NewLine}";
                File.AppendAllText(LogPath, logEntry);
            }
            catch { }
        }

        public static void LogError(string message, Exception ex)
        {
            Log($"ERROR: {message}. Exception: {ex}");
        }
    }
}
