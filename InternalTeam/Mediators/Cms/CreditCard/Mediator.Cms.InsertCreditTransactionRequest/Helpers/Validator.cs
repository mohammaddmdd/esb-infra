using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Cms.InsertCreditTransactionRequest.Helpers
{
    public class Validator
    {
        public static async Task<bool> CheckInputIsPod(DispatcherMessage dispatcherMessage, RequestModel requestModel, ILogger logger)
        {
            if (!string.IsNullOrEmpty(requestModel.CardPAN))
            {
                dispatcherMessage.ApiOptions.TryGetValue("BankName", out var bankName);
                if (string.IsNullOrEmpty(bankName))
                {
                    logger.LogWarning($"ApiOptions don't have key: BankName");
                    return false;
                }

                if (bankName?.ToLower() == "pasargad")
                {
                    if (!string.IsNullOrEmpty(requestModel.CardPAN) && (requestModel.CardPAN.Length != 16 && requestModel.CardPAN.Length != 19))
                        return false;

                    if (dispatcherMessage.ApiOptions["PodProductList"].Split(',').Any(item => item.Equals(requestModel.CardPAN.Substring(6, 2))))
                    {
                        dispatcherMessage.EndPointModel.EndPointUri = dispatcherMessage.ApiOptions["PodCmsUrl"];
                        return true;
                    }
                }
                return false;
            }
            return false;
        }
    }
}
