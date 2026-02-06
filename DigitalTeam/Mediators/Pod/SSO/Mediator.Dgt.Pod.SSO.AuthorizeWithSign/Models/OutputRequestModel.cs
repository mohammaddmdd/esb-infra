using Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Models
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
            });

            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "state", inputRequest.State);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "redirect_uri", inputRequest.RedirectUri);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "callback_uri", inputRequest.CallbackUri);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "scope", inputRequest.Scope);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "code_challenge", inputRequest.CodeChallenge);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "code_challenge_method", inputRequest.CodeChallengeMethod);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "referrer", inputRequest.Referrer);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "referrerType", inputRequest.ReferrerType);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "nationalcode", inputRequest.NationalCode);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "nationalcodeSerial", inputRequest.NationalCodeSerial);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "birthdate", inputRequest.Birthdate);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "loginAsUserId", inputRequest.LoginAsUserId);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "loginAsIdentityType", inputRequest.LoginAsIdentityType);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "loginAsIdentity", inputRequest.LoginAsIdentity);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "loginAsRelativeNationalcode", inputRequest.LoginAsRelativeNationalCode);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "loginAsUsernameChild", inputRequest.LoginAsUsernameChild);

            return urlEncodedParams;
        }
    }
}