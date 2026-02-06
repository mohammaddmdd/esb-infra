using Mediator.In.ModernBanking.SetEndPointAddress.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.ModernBanking.SetEndPointAddress.Helper
{
    public class CommonHelper
    {
        public static async Task ValidateRequest(string transactionTypeCode)
        {
            if (!string.IsNullOrEmpty(transactionTypeCode))
            {
                if (!new[] { "1", "2", "3", "4" }.Contains(transactionTypeCode))
                {
                    throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "TransactionTypeCode", ParamPath = "TransactionTypeCode" } });
                }
            }
        }
    }
}
