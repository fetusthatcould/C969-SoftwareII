using System;
using System.IO;

namespace SchedulingApp.Services
{
    public static class LogService
    {
        private static readonly string LogFilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Login_History.txt");

        public static void LogLogin(string username)
        {
            string timestampUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss 'UTC'");
            string timestampLocal = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss zzz");
            string logEntry = $"User: {username} | Login Time: {timestampUtc} ({timestampLocal}){Environment.NewLine}";

            File.AppendAllText(LogFilePath, logEntry);
        }
    }
}