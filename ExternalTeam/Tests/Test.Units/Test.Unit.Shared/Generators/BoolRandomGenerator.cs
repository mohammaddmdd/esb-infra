using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Shared.Generators
{
    public partial class RandomGenerator
    {
        public static class BoolMaker
        {
            public static bool Get()
            {
                return Faker.Boolean.Random();
            }
        }
    }
}
