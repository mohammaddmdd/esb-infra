

using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.SSO.GetListKeys.Models.ResponseModels;

public class ResponseUser
{
    [JsonProperty("preferred_username")]
    public string PreferredUsername { get; set; }

    [JsonProperty("given_name")]
    public string GivenName { get; set; }

    [JsonProperty("family_name")]
    public string FamilyName { get; set; }

    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("picture")]
    public string Picture { get; set; }

    [JsonProperty("phone_number_verified")]
    public bool? PhoneNumberVerified { get; set; }

    [JsonProperty("email_verified")]
    public bool? EmailVerified { get; set; }

    [JsonProperty("nationalcode_verified")]
    public bool? NationalcodeVerified { get; set; }
}
