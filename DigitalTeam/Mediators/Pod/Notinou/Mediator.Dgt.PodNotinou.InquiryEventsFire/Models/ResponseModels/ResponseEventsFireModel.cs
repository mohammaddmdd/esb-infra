

using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.InquiryEventsFire.Models.ResponseModels;

public class ResponseEventsFire
{
    [JsonProperty("primaryId")]
    public string PrimaryId { get; set; }

    [JsonProperty("primaryIdType")]
    public string PrimaryIdType { get; set; }

    [JsonProperty("secondaryId")]
    public string SecondaryId { get; set; }

    [JsonProperty("secondaryIdType")]
    public string SecondaryIdType { get; set; }

    [JsonProperty("mobile")]
    public string Mobile { get; set; }

    [JsonProperty("email")]
    public string Email { get; set; }

    [JsonProperty("ssoId")]
    public long? SsoId { get; set; }

    [JsonProperty("landlinePhone")]
    public string LandlinePhone { get; set; }

    [JsonProperty("requestState")]
    public string RequestState { get; set; }

    [JsonProperty("message")]
    public string Message { get; set; }

    [JsonProperty("link")]
    public string Link { get; set; }

    [JsonProperty("actionType")]
    public string ActionType { get; set; }

    [JsonProperty("usingPodInfo")]
    public bool? UsingPodInfo { get; set; }

    [JsonProperty("timestamp")]
    public long? TimeStamp { get; set; }

    [JsonProperty("registrationToken")]
    public string RegistrationToken { get; set; }

    [JsonProperty("referenceId")]
    public string ReferenceId { get; set; }


}
