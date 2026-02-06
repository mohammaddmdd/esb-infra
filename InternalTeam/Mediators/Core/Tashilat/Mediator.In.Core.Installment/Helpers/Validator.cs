using Mediator.In.Core.Installment.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.Core.Installment.Helpers
{
    public class Validator
    {
        public static void ValidateRequest(InputRequestModel inputRequestModel)
        {
            if (inputRequestModel.RequireOrganization && string.IsNullOrEmpty(inputRequestModel.OrganizationCode))
            {
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, ParamName = "OrganizationCode" } });
            }
        }
    }
}
