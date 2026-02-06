using System;
using System.Collections.Generic;
using Mediator.Ex.PodIpg.SendOtp.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.PodIpg.SendOtp.Models
{
    public class OutputRequest
    {
        public string identityType { get; set; }

        public string response_type { get; set; }

        public string scope { get; set; }

        public string nationalcode { get; set; }

        public string client_id { get; set; }

        public string referrer { get; set; }

        public string referrerType { get; set; }

        public string nationalcodeSerial { get; set; }

        public DateTime? birthdate { get; set; }

        public string loginAsUserId { get; set; }

        public string loginAsRelativeNationalcode { get; set; }

        public string loginAsUsernameChild { get; set; }

        public string codeLength { get; set; }

        public string state { get; set; }

        public string code_challenge { get; set; }

        public string code_challenge_method { get; set; }

        internal static List<KeyValuePair<string, string>> Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;


            var outputItems = new List<KeyValuePair<string, string>>();
            outputItems.AddRange(new List<KeyValuePair<string, string>>()
                                    {
                                        new KeyValuePair<string, string>(nameof(identityType), inputRequest.IdentityType),
                                        new KeyValuePair<string, string>(nameof(response_type), inputRequest.ResponseType),
                                        new KeyValuePair<string, string>(nameof(scope), inputRequest.Scope)
                                    }
                                 );

            CommonHelper.CheckNullString(outputItems, nameof(birthdate), inputRequest.BirthDate);
            CommonHelper.CheckNullString(outputItems, nameof(client_id), inputRequest.ClientId);
            CommonHelper.CheckNullString(outputItems, nameof(code_challenge), inputRequest.CodeChallenge);
            CommonHelper.CheckNullString(outputItems, nameof(code_challenge_method), inputRequest.CodeChallengeMethod);
            CommonHelper.CheckNullString(outputItems, nameof(codeLength), inputRequest.CodeLength.ToSafeString());
            CommonHelper.CheckNullString(outputItems, nameof(loginAsRelativeNationalcode), inputRequest.LoginAsRelativeNationalCode);
            CommonHelper.CheckNullString(outputItems, nameof(loginAsUserId), inputRequest.LoginAsUserId);
            CommonHelper.CheckNullString(outputItems, nameof(loginAsUsernameChild), inputRequest.LoginAsUserNameChild);
            CommonHelper.CheckNullString(outputItems, nameof(nationalcode), inputRequest.Nationalcode);
            CommonHelper.CheckNullString(outputItems, nameof(nationalcodeSerial), inputRequest.NationalCodeSerial);
            CommonHelper.CheckNullString(outputItems, nameof(referrer), inputRequest.Referrer);
            CommonHelper.CheckNullString(outputItems, nameof(referrerType), inputRequest.ReferrerType);
            CommonHelper.CheckNullString(outputItems, nameof(state), inputRequest.State);

            return outputItems;
        }
    }
}
