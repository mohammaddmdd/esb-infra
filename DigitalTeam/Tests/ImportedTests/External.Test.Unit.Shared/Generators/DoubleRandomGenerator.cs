using System;
using System.Text;
using System.Collections.Generic;

namespace Test.Unit.Shared.Generators
{
    public partial class RandomGenerator
    {
        public static class DoubleMaker
        {
            public static double Get()
            {
                return Faker.RandomNumber.Next();
            }
        }
    }
}
