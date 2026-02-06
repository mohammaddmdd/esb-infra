using System.Collections.Generic;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatGroup.Helpers
{
    public class PropertyCompareHelper 
    {
        public delegate string ActualCompareDelegate(string propertyName);
        public delegate string ExpectedCompareDelegate(string propertyName);
        public ActualCompareDelegate ActualCompareFunc;
        public ExpectedCompareDelegate ExpectedCompareFunc;
        public List<string> Properties;

        public PropertyCompareHelper(List<string> properties, ExpectedCompareDelegate expectedCompare, ActualCompareDelegate actualCompare)
        {
            Properties = properties;
            ExpectedCompareFunc = expectedCompare;
            ActualCompareFunc = actualCompare;
        }

        public void Compare()
        {
            foreach (var propertyName in Properties)
                Assert.Equal(ExpectedCompareFunc(propertyName), ActualCompareFunc(propertyName));
        }       
    }
}
