using Mediator.Core.SearchCheque.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Core.SearchCheque.Helpers
{
    public class Validator
    {
        public static async Task ValidateRequest(InputRequestModel model)
        {
            if ((!string.IsNullOrEmpty(model.ChequeStateId) && !int.TryParse(model.ChequeStateId, out _)) ||
                    (!string.IsNullOrEmpty(model.CurrencyId) && !int.TryParse(model.CurrencyId, out _)))
            {
                throw new MediatorException("RequestModelValidation", 1038);
            }
        }
    }
}
