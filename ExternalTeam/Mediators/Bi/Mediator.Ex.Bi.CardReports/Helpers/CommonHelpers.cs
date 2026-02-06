using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Bi.CardReports.Helpers
{
    public static class CommonHelpers
    {
        public static ErrorItemWithValue GetErrorItem(int rsCode, string propertyName, object propertyValue)
        {
            return new ErrorItemWithValue
            {
                Code = rsCode,
                ParamName = propertyName,
                ParamPath = propertyName,
                Values = new List<object> { propertyValue }
            };
        }
        internal static void CheckNull(Dictionary<string, string> outputItems, string propertyName, string propertyValue)
        {
            if (!string.IsNullOrEmpty(propertyValue))
                outputItems.Add(propertyName, propertyValue);
        }
        internal static void CheckNull(Dictionary<string, string> outputItems, string propertyName, int? propertyValue)
        {
            if (propertyValue != null)
                outputItems.Add(propertyName, propertyValue.ToSafeString());
        }

        internal static void CheckNull(Dictionary<string, string> outputItems, string propertyName, long? propertyValue)
        {
            if (propertyValue != null)
                outputItems.Add(propertyName, propertyValue.ToSafeString());
        }
    }
}
