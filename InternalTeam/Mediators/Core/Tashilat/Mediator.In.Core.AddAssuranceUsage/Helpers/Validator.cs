using Mediator.In.Core.AddAssuranceUsage.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.Core.AddAssuranceUsage.Helpers
{
    public class Validator
    {
        public static void ValidateRequest(InputRequestModel inputRequestModel)
        {
            if (inputRequestModel.UsedCost <= 0)
            {
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "UsedCost" } });
            }
        }
    }
}
