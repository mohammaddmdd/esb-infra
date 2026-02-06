using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Sayah.TransferAccountOwner.Models
{
    public class InputRequest
    {
        [JsonProperty("BankCode", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string BankCode { get; set; }

        [JsonProperty("FollowCode", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string FollowCode { get; set; }

        [JsonProperty("OldNationalId")]
        public string OldNationalId { get; set; }

        [JsonProperty("OldLegalId")]
        public string OldLegalId { get; set; }

        [JsonProperty("OldAccountOwnerType", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string OldAccountOwnerType { get; set; }

        [JsonProperty("NewOwner")]
        public NewOwner NewOwner { get; set; }
    }
}
