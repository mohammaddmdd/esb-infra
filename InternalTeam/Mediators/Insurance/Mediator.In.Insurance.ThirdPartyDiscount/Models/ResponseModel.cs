using Newtonsoft.Json;

namespace Mediator.In.Insurance.ThirdPartyDiscount.Models
{
    public class ResponseModel
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("hasError")]
        public bool HasError { get; set; }

        [JsonProperty("validations")]
        public object[] Validations { get; set; }

        [JsonProperty("id")]
        public int? Id { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("isSarneshin")]
        public int? IsSarneshin { get; set; }

        [JsonProperty("tedadJaani")]
        public int? TedadJaani { get; set; }

        [JsonProperty("tedadMaali")]
        public int? TedadMaali { get; set; }

        [JsonProperty("tedadSarneshin")]
        public int? TedadSarneshin { get; set; }
    }
}
