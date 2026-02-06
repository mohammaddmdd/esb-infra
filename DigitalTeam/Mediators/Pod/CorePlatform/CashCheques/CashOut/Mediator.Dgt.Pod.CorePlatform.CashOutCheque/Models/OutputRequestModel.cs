using Mediator.Dgt.Pod.CorePlatform.CashOutCheque.Helpers;

namespace Mediator.Dgt.Pod.CorePlatform.CashOutCheque.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest, string requestTransactionId, string extraInfo)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                {"amount" ,  inputRequest.Amount.ToString()},
                {"destInfo" , inputRequest.DestinationIban},
                {"sourceSheba", inputRequest.SourceIban },
                {"sayadId", inputRequest.SayadId },
                {"billPaymentNumber", requestTransactionId }
            };

            //CommonHelper.AddOnNotNullOrEmpty(queryString, "destinationAccountNumber", inputRequest.DestinationAccountNumber);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "extraInfo", extraInfo);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "chequeType", inputRequest.ChequeType);

            return queryString;
        }
    }
}