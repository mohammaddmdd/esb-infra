using Faker;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Shared.Generators
{
    public partial class RandomGenerator
    {
        public class PersonalInfoGenerator
        {
            public static string FirstName()
            {
                return Name.First();
            }
            public static string LastName()
            {
                return Name.Last();
            }
            public static string FullName()
            {
                return Name.FullName();
            }
            public static string NationalCode()
            {
                return RandomGenerator.StringMaker.GetNumeric(10);
            }
        }
    }
}
