using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ConsoleApp2202
{
    public sealed class Logger
    {
        private static Logger _instance;
        private static readonly object _lock = new object();
        private readonly object _fileLock = new object();

        private LogLevel _currentLevel = LogLevel.INFO;
        private string _filePath = "application.log";
        private long _maxSize = 1024 * 1024;

        private Logger() { }

        public static Logger GetInstance()
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new Logger();
                    }
                }
            }
            return _instance;
        }

        public void SetLogLevel(LogLevel level) => _currentLevel = level;

        public void SetFilePath(string path) => _filePath = path;

        public void LoadConfig(LoggerConfig config)
        {
            _currentLevel = config.MinLevel;
            _filePath = config.FilePath;
            _maxSize = config.MaxFileSize;
        }

        public void Log(string message, LogLevel level)
        {
            if (level < _currentLevel) return;

            lock (_fileLock)
            {
                RotateLogs();

                string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
                File.AppendAllLines(_filePath, new[] { logEntry });

                Console.WriteLine(logEntry);
            }
        }

        private void RotateLogs()
        {
            if (File.Exists(_filePath) && new FileInfo(_filePath).Length > _maxSize)
            {
                string backupPath = _filePath + ".old";
                if (File.Exists(backupPath)) File.Delete(backupPath);
                File.Move(_filePath, backupPath);
            }
        }
    }
}
