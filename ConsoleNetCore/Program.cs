using System;
using System.Diagnostics;

namespace ConsoleNetCore
{
    class Program
    {
        static void Main(string[] args)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();

            var dates = DateCalculator.GetFutureDates(DateTime.Now, intervalDays: 4, count: 14);

            foreach (var date in dates)
            {
                Console.WriteLine(date);
            }

            stopwatch.Stop();

            Console.WriteLine(Environment.NewLine + $"Elapsed Time(ms):{stopwatch.ElapsedMilliseconds}");

            if (Debugger.IsAttached)
            {
                Console.ReadLine();
            }
        }
    }
}
