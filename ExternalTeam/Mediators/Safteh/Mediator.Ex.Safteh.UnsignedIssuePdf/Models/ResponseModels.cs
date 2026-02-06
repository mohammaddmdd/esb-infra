using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.UnsignedIssuePdf.Models
{
    public class Response
    {
        [JsonProperty("unsigned_issue_pdf")]
        public string UnsignedIssuePdf { get; set; }

        [JsonProperty("res_code")]
        public long? ResCode { get; set; }

        [JsonProperty("res_message")]
        public string ResMessage { get; set; }
    }
}
