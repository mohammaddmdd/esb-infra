using Mediator.Dgt.Pod.SSO.AddRateLimit.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.AddRateLimit.Models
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
                new KeyValuePair<string, string>("identityType", inputRequest.IdentityType)
            });

            CommonHelper.AddOnNotNull(urlEncodedParams, "credit", inputRequest.Credit);
            CommonHelper.AddOnNotNull(urlEncodedParams, "creditInterval", inputRequest.CreditInterval);
            CommonHelper.AddOnNotNull(urlEncodedParams, "timeUnit", inputRequest.TimeUnit);

            return urlEncodedParams;
        }
    }
}