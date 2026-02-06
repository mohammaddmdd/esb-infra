using System;
using System.Collections.Generic;
using System.Text;

namespace Digital.Test.Unit.Shared.Generators
{
    public partial class RandomGenerator
    {
        public static class IntegerMaker
        {
            public static int Get(int min, int max)
            {
                return Faker.RandomNumber.Next(min, max);
            }

            public static int Get()
            {
                return Faker.RandomNumber.Next();
            }


            public static int NotEqual(int num)
            {
                int? myNum;
                do myNum = Faker.RandomNumber.Next();
                while (myNum == num);
                return myNum.GetValueOrDefault();
            }
        }
    }
}
