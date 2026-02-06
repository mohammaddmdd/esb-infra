
using Mediator.In.Core.ExternalChequeDeposit.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.ExternalChequeDeposit.Helpers
{
    public class Validator
    {
        public static void ValidateRequest(InputRequestModel requestModel)
        {
            if (requestModel.Acquires == null || !requestModel.Acquires.Any())
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "Acquires" } });
        }
    }
}
