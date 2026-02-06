using Newtonsoft.Json;
using Test.Unit.Mediators.Sso.Models.SubModels;

namespace Test.Unit.Mediators.Sso.Models
{
    public class ResponseTest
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
        public ErrorMessageTest ErrorMessage { get; set; }
    }
}
