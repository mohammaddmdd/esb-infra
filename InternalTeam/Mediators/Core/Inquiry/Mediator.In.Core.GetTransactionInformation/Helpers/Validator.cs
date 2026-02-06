using Mediator.In.Core.GetTransactionInformation.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.Core.GetTransactionInformation.Helpers
{
    public class Validator
    {
        public static void InputValidation(InputRequestModel inputRequestModel)
        {
            if (string.IsNullOrEmpty(inputRequestModel.TransactionId) && string.IsNullOrEmpty(inputRequestModel.AsyncTrackerId))
            {
                var errorItems = new List<ErrorItem>
                {
                    new ErrorItem { Code = 2941, ParamName = "TransactionId" },
                    new ErrorItem { Code = 2941, ParamName = "AsyncTrackerId" }
                };
                throw new MediatorException("Invalid input", 1038, errorItems);
            }
        }
    }
}
