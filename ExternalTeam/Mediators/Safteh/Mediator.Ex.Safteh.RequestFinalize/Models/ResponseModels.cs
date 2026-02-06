

using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.RequestFinalize.Models
{
    public class Response
    {
        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("multi_signed_issue_pdf")]
        public string MultiSignedIssuePdf { get; set; }

        [JsonProperty("promissory_id")]
        public string PromissoryId { get; set; }

        [JsonProperty("res_code")]
        public long? ResCode { get; set; }

        [JsonProperty("res_message")]
        public string ResMessage { get; set; }
    }
}
