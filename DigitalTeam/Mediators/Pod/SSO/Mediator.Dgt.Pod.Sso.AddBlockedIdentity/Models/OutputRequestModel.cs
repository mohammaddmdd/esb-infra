using Mediator.Dgt.Pod.Sso.AddBlockedIdentity.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Sso.AddBlockedIdentity.Models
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
                new KeyValuePair<string, string>("identity", inputRequest.Identity),
                new KeyValuePair<string, string>("identityType", inputRequest.IdentityType)
            });

            CommonHelper.AddOnNotNullOrEmpty(urlEncodedParams, "description", inputRequest.Description);

            return urlEncodedParams;
        }
    }
}