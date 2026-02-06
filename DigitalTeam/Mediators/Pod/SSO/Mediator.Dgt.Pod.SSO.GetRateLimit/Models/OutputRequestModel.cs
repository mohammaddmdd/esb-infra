using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.GetRateLimit.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "identityType", inputRequest.IdentityType }
            };

            return queryString;
        }
    }
}