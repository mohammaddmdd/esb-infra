using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Sayah.DeleteAccountWithAllOwner.Models
{
    public class InputRequest
    {
        [JsonProperty("BankCode", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string BankCode { get; set; }

        [JsonProperty("FollowCode", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string FollowCode { get; set; }

        [JsonProperty("ShebaId", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string ShebaId { get; set; }
    }
}
