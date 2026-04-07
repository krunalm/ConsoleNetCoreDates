using System;
using System.Collections.Generic;

namespace ConsoleNetCore
{
    public static class DateCalculator
    {
        /// <summary>
        /// Generates a list of future dates at a fixed day interval from the given start date.
        /// </summary>
        /// <param name="startDate">The base date (time component is ignored).</param>
        /// <param name="intervalDays">Number of days between each generated date.</param>
        /// <param name="count">How many dates to generate.</param>
        public static List<DateTime> GetFutureDates(DateTime startDate, int intervalDays, int count)
        {
            if (intervalDays <= 0)
                throw new ArgumentOutOfRangeException(nameof(intervalDays), "Interval must be positive.");
            if (count < 0)
                throw new ArgumentOutOfRangeException(nameof(count), "Count must be non-negative.");

            var baseDate = startDate.Date;
            var results = new List<DateTime>(count);

            for (int i = 1; i <= count; i++)
            {
                results.Add(baseDate.AddDays(intervalDays * i));
            }

            return results;
        }
    }
}
