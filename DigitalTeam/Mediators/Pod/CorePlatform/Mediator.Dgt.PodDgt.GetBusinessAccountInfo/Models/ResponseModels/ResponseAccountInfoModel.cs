using Newtonsoft.Json;

namespace Mediator.Dgt.PodDgt.GetBusinessAccountInfo.Models.ResponseModels
{
    public class ResponseAccountInfo
    {
        [JsonProperty("businessName")]
        public string BusinessName { get; set; }

        [JsonProperty("businessType")]
        public string BusinessType { get; set; }

        [JsonProperty("businessNationalCode")]
        public string BusinessNationalCode { get; set; }

        [JsonProperty("ownerNationalCode")]
        public string OwnerNationalCode { get; set; }

        [JsonProperty("shahabCode")]
        public string ShahabCode { get; set; }

        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }

        [JsonProperty("number")]
        public string Number { get; set; }

        [JsonProperty("sheba")]
        public string Sheba { get; set; }
    }
}
