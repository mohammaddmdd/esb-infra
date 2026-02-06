using Mediator.In.Cms.GetCardPANsOfAccountNumbers.Start.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Cms.GetCardPANsOfAccountNumbers.Start.Helpers
{
    public class Validator
    {
        public static void InputValidation(InputRequestModel inputRequestModel)
        {
            if ((inputRequestModel.AccountNumbers == null && inputRequestModel.Ibans == null) ||
                (inputRequestModel.AccountNumbers != null && (!inputRequestModel.AccountNumbers.Any() || inputRequestModel.AccountNumbers.All(item => string.IsNullOrWhiteSpace(item))) &&
                inputRequestModel.Ibans != null && (!inputRequestModel.Ibans.Any() || inputRequestModel.Ibans.All(item => string.IsNullOrWhiteSpace(item)))))
            {
                var errorItems = new List<ErrorItem> {
                    new ErrorItem { Code = 2941, Desc = string.Empty, ParamName = "AccountNumbers" },
                    new ErrorItem { Code = 2941, Desc = string.Empty, ParamName = "Ibans" }
                };
                throw new MediatorException("Invalid input", 1038, errorItems);
            }
        }
    }
}