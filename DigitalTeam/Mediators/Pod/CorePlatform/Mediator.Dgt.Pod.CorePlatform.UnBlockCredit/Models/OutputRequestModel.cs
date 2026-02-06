using Mediator.Dgt.Pod.CorePlatform.UnBlockCredit.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.CorePlatform.UnBlockCredit.Models
{
    public class OutputRequest
    {

        /// <summary>
        /// OutputModels : hash => HashCode , amount => Amount, uniqueId => TransactionId 
        /// OutputModels : description => Description , customSmsText => CustomSmsText 
        /// </summary>
        public static List<KeyValuePair<string, string>> CreateRequest(InputRequest inputRequest, string requestTransactionId)
        {
            if (inputRequest == null)
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("hashCode", inputRequest.HashCode),
                new KeyValuePair<string, string>("uniqueId", requestTransactionId)
            };

            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "amount", inputRequest.Amount.ToSafeString());
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "description", inputRequest.Description);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "customSmsText", inputRequest.CustomSmsText);


            return urlEncodedParams;
        }

    }
}
