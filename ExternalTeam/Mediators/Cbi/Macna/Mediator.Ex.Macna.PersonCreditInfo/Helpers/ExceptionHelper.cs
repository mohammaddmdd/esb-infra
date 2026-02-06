using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Macna.PersonCreditInfo.Helpers
{
    public static class ExceptionHelper
    {
        public static ErrorItemWithValue GenerateError(int rsCode, string propertyName, object value = null, string paramPath = null, string message = null)
        {
            return new ErrorItemWithValue
            {
                Code = rsCode,
                Desc = message,
                ParamName = propertyName,
                ParamPath = !string.IsNullOrWhiteSpace(paramPath) ? paramPath : propertyName,
                Values = value is null ? null : new List<object> { value }
            };
        }        
    }
}
