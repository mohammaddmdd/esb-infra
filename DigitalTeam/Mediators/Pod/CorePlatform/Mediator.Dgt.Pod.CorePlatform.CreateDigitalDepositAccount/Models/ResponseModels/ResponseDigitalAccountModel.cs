using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.CreateDigitalDepositAccount.Models.ResponseModels
{
    public class ResponseDigitalAccount
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("user")]
        public ResponseUser User { get; set; }

        [JsonProperty("business")]
        public ResponseBusiness Business { get; set; }

        [JsonProperty("metadata")]
        public string Metadata { get; set; }

        [JsonProperty("groupCode")]
        public string GroupCode { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }
    }
}