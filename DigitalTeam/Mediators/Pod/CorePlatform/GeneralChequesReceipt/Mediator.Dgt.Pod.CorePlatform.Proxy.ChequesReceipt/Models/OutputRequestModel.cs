using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.CorePlatform.Proxy.ChequesReceipt.Models
{
    public class OutputRequest
    {

        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                {"Amount" , ((long)Decimal.Truncate( inputRequest.Amount)).ToSafeString()},
                {"DestinationIban" , inputRequest.DestinationIban},
                {"SourceIban", inputRequest.SourceIban },
                {"SayadId", inputRequest.SayadId },
                {"TransactionId", inputRequest.TransactionId },
                {"TransferBillNumber" , inputRequest.TransferBillNumber }
            };

            
            return queryString;
        }
    }

}

