using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Helpers
{
    internal class ExceptionHelperTest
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