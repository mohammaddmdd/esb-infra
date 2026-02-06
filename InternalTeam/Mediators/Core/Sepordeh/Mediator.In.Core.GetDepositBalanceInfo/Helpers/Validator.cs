using Mediator.In.Core.GetDepositBalanceInfo.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetDepositBalanceInfo.Helpers
{
    public class Validator
    {
        public static void RequestValidate(InputRequestModel inputRequestModel)
        {
            var errorItems = new List<ErrorItem>();
            if (string.IsNullOrEmpty(inputRequestModel.Iban) && string.IsNullOrEmpty(inputRequestModel.NationalCode))
            {
                errorItems.Add(new ErrorItem { Code = 3064, ParamName = "Iban", ParamPath = "Iban" });
                errorItems.Add(new ErrorItem { Code = 3064, ParamName = "NationalCode", ParamPath = "NationalCode" });
            }


            if (errorItems.Any())
            {
                throw new MediatorException("Invalid request.", 1038, errorItems);
            }
        }
    }
}