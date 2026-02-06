using System.Collections.Generic;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Helpers
{
    public class PropertyCompareHelper
    {
        public delegate string ActualCompareDelegate(string propertyName);
        public delegate string ExpectedCompareDelegate(string propertyName);
        public ActualCompareDelegate ActualCompareFunc;
        public ExpectedCompareDelegate ExpectedCompareFunc;
        public Dictionary<string, string> Properties;

        public PropertyCompareHelper(Dictionary<string, string> properties, ExpectedCompareDelegate expectedCompare, ActualCompareDelegate actualCompare)
        {
            Properties = properties;
            ExpectedCompareFunc = expectedCompare;
            ActualCompareFunc = actualCompare;
        }

        public void Compare()
        {
            foreach (var property in Properties)
                Assert.Equal(ExpectedCompareFunc(property.Key), ActualCompareFunc(property.Value));
        }
    }
}
