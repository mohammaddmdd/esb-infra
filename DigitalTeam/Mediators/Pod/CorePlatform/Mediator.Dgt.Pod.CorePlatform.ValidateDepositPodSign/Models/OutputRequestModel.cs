using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.CorePlatform.ValidateDepositPodSign.Models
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
                new KeyValuePair<string, string>("depositNumber", inputRequest.DepositNumber) ,
                new KeyValuePair<string, string>("amount", ((long)Decimal.Truncate( inputRequest.Amount)).ToSafeString() ) ,
                new KeyValuePair<string, string>("date", inputRequest.Date.ToSafeString())
            });

            inputRequest.CustomerNumber.ForEach(cn => {
                urlEncodedParams.Add(new KeyValuePair<string, string>("customerNumber", cn.ToSafeString()));
            });

            return urlEncodedParams;
        }
    }
}
