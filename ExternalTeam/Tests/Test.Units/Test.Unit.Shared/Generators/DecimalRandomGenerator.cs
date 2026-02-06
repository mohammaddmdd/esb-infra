using System;
using System.Text;
using System.Collections.Generic;

namespace Test.Unit.Shared.Generators
{
    public partial class RandomGenerator
    {
        public static class DecimalMaker
        {
            public static decimal Get()
            {
                return Faker.RandomNumber.Next();
            }
        }
    }
}
