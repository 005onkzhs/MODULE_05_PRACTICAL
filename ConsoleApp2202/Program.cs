using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace ConsoleApp2202
{
    class Program
    {
        static void Main()
        {
            Logger logger = Logger.GetInstance();

            var config = new LoggerConfig
            {
                MinLevel = LogLevel.INFO,
                FilePath = "app_threads.log",
                MaxFileSize = 5000
            };
            logger.LoadConfig(config);

            List<Thread> threads = new List<Thread>();
            for (int i = 0; i < 10; i++)
            {
                int threadNum = i;
                Thread t = new Thread(() => {
                    LogLevel level = (LogLevel)(threadNum % 3);
                    logger.Log($"Сообщение от потока №{threadNum}", level);
                });
                threads.Add(t);
                t.Start();
            }

            threads.ForEach(t => t.Join());

            LogReader reader = new LogReader("app_threads.log");
            reader.ShowLogs(LogLevel.ERROR);

            Console.WriteLine("\nТест завершен. Нажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}
