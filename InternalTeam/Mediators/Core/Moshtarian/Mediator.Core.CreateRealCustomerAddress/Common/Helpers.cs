using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Core.CreateRealCustomerAddress.Common
{
    public static class Helpers
    {
        public static void ValidateRequest(RequestModel inputRequestModel)
        {
            var errorList = new List<ErrorItem>();

            if (string.IsNullOrEmpty(inputRequestModel.Plaque))
            {
                errorList.Add(new ErrorItem { Code = 3064, ParamName = $"Plaque", ParamPath = $"Plaque" });
            }
           
            else if (inputRequestModel.Plaque.Replace(".","").Any(ch => !char.IsDigit(ch)))
            {
                errorList.Add(new ErrorItem { Code = 1038, ParamName = $"Plaque", ParamPath = $"Plaque" });

            }
            if (errorList.Any())
                throw new MediatorException("Invalid input", 1038, errorList);
        }
    }
}
