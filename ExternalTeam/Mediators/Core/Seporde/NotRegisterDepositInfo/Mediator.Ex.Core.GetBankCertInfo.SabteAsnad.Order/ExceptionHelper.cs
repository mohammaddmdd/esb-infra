using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Order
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
                ParamPath = paramPath ?? propertyName,
                Values = value == null ? null : new List<object> { value }
            };
        }

        public static List<ErrorItemWithValue> GenerateErrors(int rsCode, string propertyName, object value = null, string paramPath = null, string message = null)
        {
            return new List<ErrorItemWithValue> { GenerateError(rsCode, propertyName, value, paramPath, message) };
        }
    }
}
