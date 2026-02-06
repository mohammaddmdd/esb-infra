using Mediator.In.Core.NewDepositTransaction.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.NewDepositTransaction.Helpers
{
    public class Validator
    {
        public static void ParamValidation(InputRequestModel inputRequestModel)
        {
            if (!inputRequestModel.Params.Any())
            {
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "Params" } });
            }
        }
    }
}
