using Mediator.Dgt.Pod.Sso.GetBlockedIdentity.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Sso.GetBlockedIdentity.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "identity", inputRequest.Identity },
                { "identityType", inputRequest.IdentityType }
            };

            CommonHelper.AddOnNotNullOrEmpty(queryString, "blockerIdentity", inputRequest.BlockerIdentity);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "blockerIdentityType", inputRequest.BlockerIdentityType);
            CommonHelper.AddOnNotNull(queryString, "offset", inputRequest.Offset);
            CommonHelper.AddOnNotNull(queryString, "size", inputRequest.Size);

            return queryString;
        }
    }
}