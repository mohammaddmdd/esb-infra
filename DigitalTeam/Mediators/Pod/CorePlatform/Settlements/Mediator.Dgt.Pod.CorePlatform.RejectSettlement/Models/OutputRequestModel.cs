using Mediator.Dgt.Pod.CorePlatform.RejectSettlement.Helpers;

namespace Mediator.Dgt.Pod.CorePlatform.RejectSettlement.Models
{
    /// <summary>
    ///  OutputModels : uniqueId => OriginalTransactionId , settlementId => settlementId
    /// </summary>
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>();
         

            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "uniqueId", inputRequest.OriginalTransactionId);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "settlementId", inputRequest.SettlementId);
         

            return urlEncodedParams;
        }
    }
}