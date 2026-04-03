using System;
using System.IO.Ports;
using System.Text.RegularExpressions;
using System.Threading;

namespace Sender
{
    public class Program
    {
        public static void Main(string[] args)
        {
            SerialPort port = new SerialPort("COM1", 115200);
            port.Open();

            Random rnd = new Random();

            while (true)
            {
                string telegram = File.ReadAllText("TextFile1.txt");

                bool isVerbruik = rnd.Next(2) == 0;

                double verbruik = isVerbruik ? rnd.NextDouble() * 5 : 0;
                double injectie = isVerbruik ? 0 : rnd.NextDouble() * 3;

                telegram = Regex.Replace(telegram, @"1-0:1\.7\.0\([^\)]+\)", $"1-0:1.7.0({verbruik:00.000}*kW)");

                telegram = Regex.Replace(telegram, @"1-0:2\.7\.0\([^\)]+\)", $"1-0:2.7.0({injectie:00.000}*kW)");

                port.WriteLine(telegram);

                Thread.Sleep(1000);
            }
        }
    }   
}
