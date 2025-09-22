using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VadimKornienkoWork
{
    public static class Logger
    {
        private static readonly string PathLog = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app.log");
        public static void Log(string text)
        {
            try
            {
                File.AppendAllText(PathLog, text + Environment.NewLine);
            }
            catch { }
        }
    }
}
