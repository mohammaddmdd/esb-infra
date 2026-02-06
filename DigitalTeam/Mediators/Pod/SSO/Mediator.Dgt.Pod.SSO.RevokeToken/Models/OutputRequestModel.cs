using Mediator.Dgt.Pod.SSO.RevokeToken.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.RevokeToken.Models
{
    internal class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>();
            urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("token", inputRequest.Token),
                new KeyValuePair<string, string>("token_type_hint", inputRequest.TokenTypeHint),
            });

            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "code_verifier", inputRequest.CodeVerifier);

            return urlEncodedParams;

        }
    }
}
