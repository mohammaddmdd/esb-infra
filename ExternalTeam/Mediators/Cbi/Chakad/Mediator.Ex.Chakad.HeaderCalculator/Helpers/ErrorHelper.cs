using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.Chakad.HeaderCalculator.Helpers
{
    public static class ErrorHelper
    {
        public static void GenerateErrorList(List<ErrorItem> errorList, int code, string paramPath, string paramName)
        {
            errorList.Add(GenerateErrorItem(code, paramPath, paramName));
        }
        private static ErrorItem GenerateErrorItem(int code, string paramPath, string paramName)
        {
            return new ErrorItem { Code = code, ParamPath = paramPath, ParamName = paramName };
        }
    }
}
