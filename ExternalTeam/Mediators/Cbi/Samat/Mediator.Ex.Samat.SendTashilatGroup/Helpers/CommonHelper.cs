using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.Samat.SendTashilatGroup.Helpers
{
    public static class CommonHelper
    {
        public static ErrorItemWithValue GetErrorItem(int rsCode, string propertyName, string paramPath, object propertyValue = null)
        {
            return new ErrorItemWithValue
            {
                Code = rsCode,
                ParamName = propertyName,
                ParamPath = paramPath,
                Values = propertyValue != null ? new List<object> { propertyValue } : null
            };
        }
    }
}
