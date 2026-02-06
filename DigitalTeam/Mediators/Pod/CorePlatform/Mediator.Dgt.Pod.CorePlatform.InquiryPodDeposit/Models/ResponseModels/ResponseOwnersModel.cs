using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Models.ResponseModels
{
    public class ResponseOwners
    {
        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("userId")]
        public long? UserId { get; set; }

        [JsonProperty("personType")]
        public long? PersonType { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("ownerPercent")]
        public long? OwnerPercent { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }
    }
}
