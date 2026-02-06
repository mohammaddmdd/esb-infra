using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mediator.In.Cms.CardIssuanceInquiry.Models
{
    public class OutputRequestModel
    {
        public static Dictionary<string, string> GenerateQueryStringRequest(DispatcherMessage dispatcherMessage, string publicKey, InputRequestModel requestModel)
        {
            var username = dispatcherMessage.ApiOptions["CMSHttpUsername"];
            var password = dispatcherMessage.ApiOptions["CMSHttpPassword"];
            return new Dictionary<string, string>()
             {
                   { "serviceName", "cardIssuanceInquiry" },
                   { "userName", username },
                   { "password", password },
                   { "cardPAN", requestModel.CardNumber },
                   { "transactionId", requestModel.TransactionId },
                   { "publicKeyStr",publicKey },
              };
        }
    }
}