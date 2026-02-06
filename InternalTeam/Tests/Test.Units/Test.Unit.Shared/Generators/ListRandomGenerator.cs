using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Test.Unit.Shared.Generators
{
    public partial class RandomGenerator
    {
        public static class ListMaker
        {
            public static List<string> GetString(int size = 0)
            {
                return size > 0 ? Enumerable.Range(0, size).Select(s => StringMaker.Get(10)).ToList() : new List<string>();
            }

            public static List<string> GetString(int argumentSize, int size = 0)
            {
                return size > 0 ? Enumerable.Range(0, size).Select(s => StringMaker.Get(argumentSize)).ToList() : new List<string>();
            }

            public static List<int> GetInt(int size = 0)
            {
                return size > 0 ? Enumerable.Range(0, size).Select(s => IntegerMaker.Get()).ToList() : new List<int>();
            }

            public static List<long> GetLong(int size = 0)
            {
                return size > 0 ? Enumerable.Range(0, size).Select(s => LongMaker.Get()).ToList() : new List<long>();
            }
        }
    }
}
