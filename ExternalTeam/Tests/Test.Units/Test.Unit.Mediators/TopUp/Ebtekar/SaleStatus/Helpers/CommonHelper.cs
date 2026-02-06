using System.Collections.Generic;

namespace Test.Unit.Mediators.TopUp.Ebtekar.SaleStatus.Helpers
{
    public static class CommonHelper
    {
        internal static void CheckNullString(Dictionary<string, string> queryString, string propertyName, string propertyValue)
        {
            if (!string.IsNullOrWhiteSpace(propertyValue))
                queryString.Add(propertyName, propertyValue);
        }
    }
}
