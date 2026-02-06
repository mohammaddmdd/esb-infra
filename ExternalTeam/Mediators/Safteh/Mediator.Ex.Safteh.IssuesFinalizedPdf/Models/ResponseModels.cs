using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.IssuesFinalizedPdf.Models
{
    public class Response
    {
        [JsonProperty("multi_signed_issue_pdf")]
        public string MultiSignedIssuePdf { get; set; }

        [JsonProperty("res_code")]
        public long? ResCode { get; set; }

        [JsonProperty("res_message")]
        public string ResMessage { get; set; }
    }
}
