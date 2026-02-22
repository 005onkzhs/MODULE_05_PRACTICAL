using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2202
{
    public class LogReader
    {
        private readonly string _filePath;

        public LogReader(string filePath) => _filePath = filePath;

        public void ShowLogs(LogLevel filter)
        {
            if (!File.Exists(_filePath)) return;

            Console.WriteLine($"\n--- ФИЛЬТР ЛОГОВ (Уровень: {filter}) ---");
            var lines = File.ReadAllLines(_filePath);

            foreach (var line in lines)
            {
                if (line.Contains($"[{filter}]"))
                {
                    Console.WriteLine(line);
                }
            }
        }
    }
}
