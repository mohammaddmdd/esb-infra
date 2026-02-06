using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Harim.GenerateOtpWithTreadChat.Order.Helpers
{
    public static class CommonHelper
    {
        public static void GetErrorItems(List<ErrorItemWithValue> errors, int rsCodeType, string propertyName, object propertyValue)
        {
            errors.Add(GetErrorItem(rsCodeType, propertyName, propertyValue));
        }
        private static ErrorItemWithValue GetErrorItem(int rsCodeType, string propertyName, object propertyValue)
        {
            return new ErrorItemWithValue
            {
                Code = rsCodeType,
                ParamName = !string.IsNullOrWhiteSpace(propertyName) ? propertyName : null,
                ParamPath = !string.IsNullOrWhiteSpace(propertyName) ? propertyName : null,
                Values = new List<object> { propertyValue }
            };
        }
    }
}
