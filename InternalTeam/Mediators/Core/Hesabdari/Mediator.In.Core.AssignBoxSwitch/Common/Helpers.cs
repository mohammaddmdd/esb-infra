using Mediator.In.Core.AssignBoxSwitch.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.AssignBoxSwitch.Common
{
    public static class Helpers
    {
        public static void ValidateRequest(InputRequestModel inputRequestModel)
        {
            var errorList = new List<ErrorItem>();
            if (!inputRequestModel.Currencies.Any() || inputRequestModel.Currencies.Any(string.IsNullOrEmpty))
            {
                errorList.Add(new ErrorItem { Code = 3064, ParamName = $"Currencies", ParamPath = $"Currencies" });
            }
            if (string.IsNullOrEmpty(inputRequestModel.BranchId))
            {
                errorList.Add(new ErrorItem { Code = 3064, ParamName = $"BranchId", ParamPath = $"BranchId" });
            }
            else if (inputRequestModel.BranchId.Any(ch => !char.IsDigit(ch)))
            {
                errorList.Add(new ErrorItem { Code = 1038, ParamName = $"BranchId", ParamPath = $"BranchId" });

            }
            if (errorList.Any())
                throw new MediatorException("Invalid input", 1038, errorList);

        }
        public static string GetCurrencies(this List<string> values)
        {
            return string.Join("','", values);
        }
    }
}
