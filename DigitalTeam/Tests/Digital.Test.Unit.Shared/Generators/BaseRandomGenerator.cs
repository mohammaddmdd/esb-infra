using System;

namespace Digital.Test.Unit.Shared.Generators
{
    public partial class RandomGenerator
    {
        private static readonly Random _random;

        static RandomGenerator()
        {
            _random = new Random();
        }                      
    }
}
