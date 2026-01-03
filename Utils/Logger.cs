using System;
using System.IO;

namespace RemoteDesktopApp.Utils
{
    public static class Logger
    {
        private static readonly string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
        private static readonly object lockObject = new object();
        
        static Logger()
        {
            if (!Directory.Exists(logPath))
                Directory.CreateDirectory(logPath);
        }
        
        public static void Log(string message, LogLevel level = LogLevel.Info)
        {
            string logFile = Path.Combine(logPath, $"remote_{DateTime.Now:yyyyMMdd}.log");
            string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
            
            lock (lockObject)
            {
                File.AppendAllText(logFile, logEntry + Environment.NewLine);
            }
            
            Console.WriteLine(logEntry);
        }
        
        public enum LogLevel
        {
            Info,
            Warning,
            Error,
            Debug
        }
    }
}