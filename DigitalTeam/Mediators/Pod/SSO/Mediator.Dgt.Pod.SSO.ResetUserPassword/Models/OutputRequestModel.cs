using Mediator.Dgt.Pod.SSO.ResetUserPassword.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.ResetUserPassword.Models
{
    public static class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>();

            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "identityType", inputRequest.IdentityType);
            CommonHelper.AddOnNotNull(urlEncodedParams, "clearPassword", inputRequest.ClearPassword);
            CommonHelper.AddOnNotNull(urlEncodedParams, "forceLogOut", inputRequest.ForceLogOut);

            return urlEncodedParams;
        }
    }
}
