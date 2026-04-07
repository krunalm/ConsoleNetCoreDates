using System;
using System.Collections.Generic;
using Xunit;

namespace ConsoleNetCore.Tests
{
    public class DateCalculatorTests
    {
        [Fact]
        public void GetFutureDates_ReturnsCorrectCount()
        {
            var result = DateCalculator.GetFutureDates(new DateTime(2024, 1, 1), intervalDays: 4, count: 14);

            Assert.Equal(14, result.Count);
        }

        [Fact]
        public void GetFutureDates_CalculatesCorrectDates()
        {
            var start = new DateTime(2024, 1, 1);
            var result = DateCalculator.GetFutureDates(start, intervalDays: 4, count: 3);

            Assert.Equal(new DateTime(2024, 1, 5), result[0]);
            Assert.Equal(new DateTime(2024, 1, 9), result[1]);
            Assert.Equal(new DateTime(2024, 1, 13), result[2]);
        }

        [Fact]
        public void GetFutureDates_StripsTimeComponent()
        {
            // Pass a DateTime with a time component — results should be based on date only
            var startWithTime = new DateTime(2024, 6, 15, 14, 30, 0);
            var result = DateCalculator.GetFutureDates(startWithTime, intervalDays: 7, count: 1);

            Assert.Equal(new DateTime(2024, 6, 22), result[0]);
            Assert.Equal(TimeSpan.Zero, result[0].TimeOfDay);
        }

        [Fact]
        public void GetFutureDates_WithCountZero_ReturnsEmptyList()
        {
            var result = DateCalculator.GetFutureDates(DateTime.Now, intervalDays: 1, count: 0);

            Assert.Empty(result);
        }

        [Fact]
        public void GetFutureDates_WithSingleDay_Interval()
        {
            var start = new DateTime(2024, 3, 1);
            var result = DateCalculator.GetFutureDates(start, intervalDays: 1, count: 5);

            for (int i = 0; i < result.Count; i++)
            {
                Assert.Equal(start.AddDays(i + 1), result[i]);
            }
        }

        [Fact]
        public void GetFutureDates_ThrowsOnZeroInterval()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                DateCalculator.GetFutureDates(DateTime.Now, intervalDays: 0, count: 5));
        }

        [Fact]
        public void GetFutureDates_ThrowsOnNegativeInterval()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                DateCalculator.GetFutureDates(DateTime.Now, intervalDays: -1, count: 5));
        }

        [Fact]
        public void GetFutureDates_ThrowsOnNegativeCount()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                DateCalculator.GetFutureDates(DateTime.Now, intervalDays: 4, count: -1));
        }

        [Fact]
        public void GetFutureDates_DatesAreInAscendingOrder()
        {
            var result = DateCalculator.GetFutureDates(new DateTime(2024, 1, 1), intervalDays: 10, count: 100);

            for (int i = 1; i < result.Count; i++)
            {
                Assert.True(result[i] > result[i - 1]);
            }
        }

        [Fact]
        public void GetFutureDates_ConsistentSpacingBetweenDates()
        {
            var result = DateCalculator.GetFutureDates(new DateTime(2024, 1, 1), intervalDays: 4, count: 14);

            for (int i = 1; i < result.Count; i++)
            {
                Assert.Equal(TimeSpan.FromDays(4), result[i] - result[i - 1]);
            }
        }
    }
}
