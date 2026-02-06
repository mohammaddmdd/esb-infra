using Mediator.Dgt.Pod.SSO.SignInWithSign.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.SignInWithSign.Models
{
    public static class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>();
            urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("response_type", inputRequest.ResponseType),
                new KeyValuePair<string, string>("identity", inputRequest.Identity),
                new KeyValuePair<string, string>("identityType", inputRequest.IdentityType),
                new KeyValuePair<string, string>("key_id", inputRequest.KeyId),
                new KeyValuePair<string, string>("timestamp", inputRequest.Timestamp)
            });

            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "state", inputRequest.State);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "client_id", inputRequest.ClientId);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "redirect_uri", inputRequest.RedirectUri);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "callback_uri", inputRequest.CallbackUri);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "scope", inputRequest.Scope);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "code_challenge", inputRequest.CodeChallenge);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "code_challenge_method", inputRequest.CodeChallengeMethod);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "referrer", inputRequest.Referrer);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "referrerType", inputRequest.ReferrerType);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "linkDeliveryType", inputRequest.LinkDeliveryType);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "disContinueUrl", inputRequest.DisContinueUrl);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "resetPasswordUrl", inputRequest.ResetPasswordUrl);

            return urlEncodedParams;
        }
    }
}
