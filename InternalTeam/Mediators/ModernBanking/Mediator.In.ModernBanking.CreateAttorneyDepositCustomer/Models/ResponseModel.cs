using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.CreateAttorneyDepositCustomer.Models
{
    public class ResponseModel
    {
        [JsonProperty("uniqueNumber")]
        public string UniqueNumber { get; set; }
        [JsonProperty("recordVersion")]
        public string RecordVersion { get; set; }
        [JsonProperty("status")]
        public string Status { get; set; }
        [JsonProperty("blockedAmount")]
        public string BlockedAmount { get; set; }
        [JsonProperty("createDateTime")]
        public string CreateDateTime { get; set; }
        [JsonProperty("brokerPermission")]
        public string BrokerPermission { get; set; }
        [JsonProperty("brokerTransferAmount")]
        public string BrokerTransferAmount { get; set; }
    }
    public class ErrorResponseModel
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("detail")]
        public string Detail { get; set; }
        [JsonProperty("errors")]
        public Dictionary<string, List<string>> Errors { get; set; }
    }
}
