using Mediator.Cms.GetCustomerCardsInfo.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Cms.GetCustomerCardsInfo.Helpers
{
    public class Validators
    {
        public static async Task CheckDepositNumber(IRequestManager requestManager, InputRequestModel request)
        {
            if (string.IsNullOrEmpty(request.DepositNumber))
            {
                throw new MediatorException("InvalidDepositNumber", 1038, new List<ErrorItem> { new ErrorItem() { Code = 2941, ParamName = "DepositNumber" } });
            }
        }
    }
}
