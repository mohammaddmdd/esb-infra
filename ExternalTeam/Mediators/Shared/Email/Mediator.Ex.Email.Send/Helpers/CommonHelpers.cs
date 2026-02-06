using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.Email.Send.Helpers
{
    public static class CommonHelpers
    {
        public static ErrorItemWithValue GetErrorItem(int rsCodeType, string propertyName, object propertyValue)
        {
            return new ErrorItemWithValue
            {
                Code = rsCodeType,
                ParamName = propertyName,
                ParamPath = propertyName,
                Values = new List<object> { propertyValue }
            };
        }        
    }
}
