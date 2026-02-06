using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Shared.Generators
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
            public static TimeSpan GetTimeSpan()
            {
                return TimeSpan.FromTicks(GetMiladi().Ticks);
            }
        }
    }
}
