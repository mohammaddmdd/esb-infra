using Newtonsoft.Json;
using Mediator.Ex.Pod.AddUser.Helpers;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.AddUser.Models
{
    public class OutputRequest
    {
        [JsonProperty("preferred_username")]
        public string PreferredUsername { get; set; }

        [JsonProperty("given_name")]
        public string GivenName { get; set; }

        [JsonProperty("family_name")]
        public string FamilyName { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("phone_number")]
        public int PhoneNumber { get; set; }

        [JsonProperty("referrer")]
        public string Referrer { get; set; }

        [JsonProperty("referrerType")]
        public string ReferrerType { get; set; }

        [JsonProperty("client_metadata")]
        public string ClientMetadata { get; set; }

        [JsonProperty("user_metadata")]
        public string UserMetadata { get; set; }

        [JsonProperty("verify")]
        public string Verify { get; set; }

        [JsonProperty("creatorIdentity")]
        public string CreatorIdentity { get; set; }

        [JsonProperty("creatorType")]
        public string CreatorType { get; set; }

        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var outputParams = new List<KeyValuePair<string, string>>();
            outputParams.AddRange(new List<KeyValuePair<string, string>>()
                                    {
                                        new KeyValuePair<string, string>("preferred_username", inputRequest.PreferredUsername),
                                        new KeyValuePair<string, string>("phone_number", inputRequest.PhoneNumber.ToString()),
                                        new KeyValuePair<string, string>("nationalcode", inputRequest.NationalCode)
                                    }
                                 );

            CommonHelper.AddOnNotNullOrEmpty(outputParams, "given_name", inputRequest.GivenName);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "family_name", inputRequest.FamilyName);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "email", inputRequest.Email);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "referrer", inputRequest.Referrer);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "referrerType", inputRequest.ReferrerType);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "client_metadata", inputRequest.ClientMetadata);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "user_metadata", inputRequest.UserMetadata);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "verify", inputRequest.Verify);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "creatorIdentity", inputRequest.CreatorIdentity);
            CommonHelper.AddOnNotNullOrEmpty(outputParams, "creatorType", inputRequest.CreatorType);

            return outputParams;
        }
    }
}