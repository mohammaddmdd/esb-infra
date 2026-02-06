using Mediator.Dgt.Pod.CorePlatform.CashInCheque.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.CorePlatform.CashInCheque.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest, string requestTransactionId, string extraInfo)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                {"amount" ,  inputRequest.Amount.ToSafeString()},
                {"destSheba" , inputRequest.DestinationIban},
                {"sourceSheba", inputRequest.SourceIban },
                {"sayadId", inputRequest.SayadId },
                {"billPaymentNumber", requestTransactionId }
            };

            CommonHelper.AddOnNotNullOrEmpty(queryString, "extraInfo", extraInfo);

            return queryString;
        }
    }
}