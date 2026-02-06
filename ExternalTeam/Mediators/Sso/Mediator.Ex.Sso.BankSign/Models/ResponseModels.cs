using Mediator.Ex.Sso.BankSign.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sso.BankSign.Models
{
    public class Response
    {
        [JsonProperty("rs_code")]
        public int RsCode { get; set; }

        [JsonProperty("guid")]
        public string Guid { get; set; }

        [JsonProperty("request_id")]
        public string RequestId { get; set; }

        [JsonProperty("signed_data")]
        public string SignedData { get; set; }

        [JsonProperty("error_message")]
        public ErrorMessage ErrorMessage { get; set; }
    }   
}
