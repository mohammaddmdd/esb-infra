using System;
using System.Collections.Generic;
using System.Text;

namespace Digital.Test.Unit.Shared.Generators
{
    public partial class RandomGenerator
    {
        public static class DateTimeMaker
        {
            public static DateTime GetMiladi()
            {
                DateTime start = new DateTime(1995, 1, 1);
                int range = (DateTime.Today - start).Days;
                return start.AddDays(_random.Next(range)).AddHours(_random.Next(0, 24)).AddMinutes(_random.Next(0, 60)).AddSeconds(_random.Next(0, 60));
            }
            public static string GetPersianDateTime()
            {
                string RandomPersianDateTime = string.Empty;
                RandomPersianDateTime = $"{ RandomGenerator.IntegerMaker.Get(1400, 1500)}/{RandomGenerator.IntegerMaker.Get(10, 12)}/{RandomGenerator.IntegerMaker.Get(10, 29)} {RandomGenerator.IntegerMaker.Get(10, 23)}:{RandomGenerator.IntegerMaker.Get(10, 59)}:{RandomGenerator.IntegerMaker.Get(10, 59)}";
                return RandomPersianDateTime;
            }
            public static string GetPersianDateTimeWithMinuteAccuracy()
            {
                string RandomPersianDateTime = string.Empty;
                RandomPersianDateTime = $"{RandomGenerator.IntegerMaker.Get(1400, 1500)}/{RandomGenerator.IntegerMaker.Get(10, 12)}/{RandomGenerator.IntegerMaker.Get(10, 29)} {RandomGenerator.IntegerMaker.Get(10, 23)}:{RandomGenerator.IntegerMaker.Get(10, 59)}";
                return RandomPersianDateTime;
            }
            public static string GetShamsiDateTime()
            {
                string RandomPersianDateTime = string.Empty;
                RandomPersianDateTime = $"{ RandomGenerator.IntegerMaker.Get(1400, 1500)}/{RandomGenerator.IntegerMaker.Get(10, 12)}/{RandomGenerator.IntegerMaker.Get(10, 29)}";
                return RandomPersianDateTime;
            }
        }
    }
}