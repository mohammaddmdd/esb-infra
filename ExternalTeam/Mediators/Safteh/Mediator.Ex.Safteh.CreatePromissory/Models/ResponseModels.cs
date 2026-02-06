using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.CreatePromissory.Models
{
    public class Response
    {
        [JsonProperty("res_code")]
        public long? ResCode { get; set; }

        [JsonProperty("res_message")]
        public string ResMessage { get; set; }

        [JsonProperty("amount")]
        public long? Amount { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("terminal_id")]
        public long? TerminalId { get; set; }

        [JsonProperty("treasury_id")]
        public string TreasuryId { get; set; }

        [JsonProperty("request_id")]
        public string RequestId { get; set; }
    }
}
