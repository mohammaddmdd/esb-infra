using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.CreateDigitalDepositAccount.Models.ResponseModels
{
    public class ResponseBusiness
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("imageInfo")]
        public ResponseImageInfo ImageInfo { get; set; }

        [JsonProperty("image")]
        public string Image { get; set; }

        [JsonProperty("numOfProducts")]
        public long? NumOfProducts { get; set; }

        [JsonProperty("rate")]
        public ResponseRate Rate { get; set; }

        [JsonProperty("sheba")]
        public string Sheba { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("serviceCallName")]
        public string ServiceCallName { get; set; }

        [JsonProperty("ssoId")]
        public string SsoId { get; set; }
    }
}