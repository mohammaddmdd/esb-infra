using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.PodChat.CreateThread.Mock.Helpers
{
    public static class CommonHelper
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
