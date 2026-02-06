using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Shared.Generators
{
    public partial class RandomGenerator
    {
        public static class LongMaker
        {
            public static long Get()
            {
                return Convert.ToInt64(IntegerMaker.Get()+int.MaxValue);
            }

            public static long Get(int min, int max)
            {
                return Faker.RandomNumber.Next(min, max);
            }

            public static long GetUniversalDateTime()
            {
                DateTime sourceDate = new DateTime(1970, 1, 1);
                TimeSpan span = DateTime.Now.ToUniversalTime() - sourceDate;
                return (long)span.TotalMilliseconds;
            }
        }
    }
}
