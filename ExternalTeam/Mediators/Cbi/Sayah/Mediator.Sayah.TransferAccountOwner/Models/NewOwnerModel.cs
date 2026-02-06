using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Sayah.TransferAccountOwner.Models
{
    public class NewOwner
    {
        [JsonProperty("CustomerType", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string CustomerType { get; set; }

        [JsonProperty("NationalCd")]
        public string NationalCd { get; set; }

        [JsonProperty("LegalId")]
        public string LegalId { get; set; }

        [JsonProperty("ShahabCd", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string ShahabCd { get; set; }

        [JsonProperty("Sex")]
        public string Sex { get; set; }

        [JsonProperty("SpecialCases")]
        public string SpecialCases { get; set; }
    }
}
