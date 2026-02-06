using Mediator.In.Core.HasCustomerCurrentAccount.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.Core.HasCustomerCurrentAccount.Helpers
{
    public class ValidationHelper
    {
        public static void ValidateRequest(InputRequestModel inputRequestModel)
        {
            if (string.IsNullOrWhiteSpace(inputRequestModel.CustomerNumber) && string.IsNullOrWhiteSpace(inputRequestModel.NationalCode))
            {
                var customerNumberCode = inputRequestModel.CustomerNumber is null ? 1038 : 3064;
                var nationalCodeCode = inputRequestModel.NationalCode is null ? 1038 : 3064;
                var errorList = new List<ErrorItem>
                    {
                        new ErrorItem { Code = customerNumberCode, ParamName = "CustomerNumber", ParamPath = "CustomerNumber" },
                        new ErrorItem { Code = nationalCodeCode, ParamName = "NationalCode", ParamPath = "NationalCode" }
                    };
                throw new MediatorException("The input model is invalid.", 1038, errorList);
            }
        }
    }
}
