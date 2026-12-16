using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Week3_Prototype
{
    public static class AppLogger
    {
        private static readonly object SyncRoot = new();

        public static string LogPath =>
            Path.Combine(
                AppFileService.AppFolder,
                "application.log");

        public static void Log(
            string level, string message)
        {
            try
            {
                string safeMessage = message
                    .Replace("\r", " ")
                    .Replace("\n", " ")
                    .Replace("\t", " ");

                string line =
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | " +
                    $"{level} | " +
                    $"v{Application.ProductVersion} | " +
                    safeMessage;

                lock (SyncRoot)
                {
                    Directory.CreateDirectory(
                        AppFileService.AppFolder);

                    File.AppendAllText(
                        LogPath,
                        line + Environment.NewLine,
                        Encoding.UTF8);
                }
            }
            catch (UnauthorizedAccessException)
            {
                Debug.WriteLine(
                    "Unable to write application log: access denied.");
            }
            catch (IOException)
            {
                Debug.WriteLine(
                    "Unable to write application log: file unavailable.");
            }
        }
    }
}
