using Mediator.Dgt.Pod.SSO.EditUser.Helpers;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.EditUser.Models
{
    internal static class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest, bool isNationalCodeTrust, ILogger logger)
        {
            if (inputRequest == null)
                return null;

            var outputParams = new List<KeyValuePair<string, string>>();

            CommonHelper.AddOnNotNullOrEmpty(outputParams, "identityType", inputRequest.IdentityType);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "device_uid", inputRequest.DeviceUid);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "preferred_username", inputRequest.PreferredUsername);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "given_name", inputRequest.GivenName);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "family_name", inputRequest.FamilyName);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "phone_number", inputRequest.PhoneNumber);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "email", inputRequest.Email);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "picture", inputRequest.Picture);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "user_metadata", inputRequest.UserMetadata);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "client_metadata", inputRequest.ClientMetadata);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "signatureImage", inputRequest.SignatureImage);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "nationalcode", inputRequest.NationalCode);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "foreignCode", inputRequest.ForeignCode);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "birthdate", inputRequest.Birthdate?.ReplaceRegex("/", "-", logger));
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "exchangecode", inputRequest.ExchangeCode);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "sejamcode", inputRequest.SejamCode);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "nationalcodeSerial", inputRequest.NationalCodeSerial);

            CommonHelper.AddOnTrue(outputParams, "nationalcode_trust", isNationalCodeTrust);

            return outputParams;
        }
    }
}