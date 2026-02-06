using Mediator.Dgt.Pod.Sso.UpdateRateLimit.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Sso.UpdateRateLimit.Models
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
                new KeyValuePair<string, string>("identityType", inputRequest.IdentityType),
                new KeyValuePair<string, string>("credit", inputRequest.Credit.ToString()),
                new KeyValuePair<string, string>("creditInterval", inputRequest.CreditInterval.ToString())
            });

            CommonHelper.AddOnNotNull(urlEncodedParams, "timeUnit", inputRequest.TimeUnit);

            return urlEncodedParams;
        }
    }
}