using Digital.Test.Unit.Shared.Helpers;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.SSO.RevokeToken.Models
{
    public class OutputRequestTest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>();
            urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("token", inputRequest.Token),
                new KeyValuePair<string, string>("token_type_hint", inputRequest.TokenTypeHint),
            });

            CommonHelper.AddOnNotNull(urlEncodedParams, "code_verifier", inputRequest.CodeVerifier);

            return urlEncodedParams;

        }
    }
}
