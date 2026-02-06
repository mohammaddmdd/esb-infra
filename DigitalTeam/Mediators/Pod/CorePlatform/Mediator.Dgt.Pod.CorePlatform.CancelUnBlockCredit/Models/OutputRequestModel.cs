using Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCredit.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCredit.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest, string requestTransactionId)
        {
            if (string.IsNullOrWhiteSpace(requestTransactionId))
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>();
            urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("uniqueId", requestTransactionId)
            });

            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "unBlockId", inputRequest.UnBlockId.ToSafeString());

            return urlEncodedParams;
        }
    }
}
