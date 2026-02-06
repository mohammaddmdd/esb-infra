using Mediator.In.Core.CanWithdrawFromDeposit.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.CanWithdrawFromDeposit.Helpers
{
    public class Validator
    {
        public static void ValidateInputRequest(InputRequestModel inputRequest)
        {
            var errorItems = new List<ErrorItem>();

            if (inputRequest.CustomerNumbers != null && inputRequest.CustomerNumbers.Any())
            {
                for (int i = 0; i < inputRequest.CustomerNumbers.Count; i++)
                {
                    if (string.IsNullOrEmpty(inputRequest.CustomerNumbers[i]))
                    {
                        errorItems.Add(new ErrorItem { Code = 3064, ParamName = $"CustomerNumbers", ParamPath = $"CustomerNumbers[{i}]" });
                    }
                    else if (inputRequest.CustomerNumbers[i].Any(ch => !char.IsDigit(ch)))
                    {
                        errorItems.Add(new ErrorItem { Code = 1038, ParamName = $"CustomerNumbers", ParamPath = $"CustomerNumbers[{i}]" });
                    }
                }
            }

            if (errorItems.Any())
            {
                throw new MediatorException("Invalid request.", 1038, errorItems);
            }
        }
    }
}
