using Mediator.Dgt.Pod.CorePlatform.DepositPodSignList.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.CorePlatform.DepositPodSignList.Models
{
    public class OutputRequest
    {

        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>();
            urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("depositOrIban", inputRequest.DepositOrIban) ,
                new KeyValuePair<string, string>("amount", ((long)Decimal.Truncate( inputRequest.Amount)).ToSafeString()) ,

            });

            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "date", inputRequest.Date.ToSafeString());

            return urlEncodedParams;
        }


    }
}
