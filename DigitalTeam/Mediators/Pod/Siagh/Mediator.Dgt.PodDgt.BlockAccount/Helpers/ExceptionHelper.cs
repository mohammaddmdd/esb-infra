using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Dgt.Pod.CorePlatform.BlockAccount.Helpers
{
    public class ExceptionHelper
    {
        public static ErrorItemWithValue GenerateError(int rsCode, string propertyName, object value = null, string paramPath = null, string message = null)
        {
            return new ErrorItemWithValue
            {
                Code = rsCode,
                Desc = message,
                ParamName = propertyName,
                ParamPath = paramPath == null ? propertyName : paramPath,
                Values = value == null ? null : new List<object> { value }
            };
        }
    }
}
