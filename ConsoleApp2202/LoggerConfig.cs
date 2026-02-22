using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2202
{
    public class LoggerConfig
    {
        public LogLevel MinLevel { get; set; }
        public string FilePath { get; set; }
        public long MaxFileSize { get; set; }
    }
}
