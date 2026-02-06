using Newtonsoft.Json;

namespace Mediator.In.SSO.BankSign.Models
{
    public class ResponseModel
    {
        [JsonProperty("rs_code")]
        public int RsCode { get; set; }

        [JsonProperty("guid")]
        public string Guid { get; set; }

        [JsonProperty("request_id")]
        public string DemandIdentifier { get; set; }

        [JsonProperty("signed_data")]
        public string SignedData { get; set; }

        [JsonProperty("error_message")]
        public ErrorMessage ErrorMessage { get; set; }
    }


    public class ErrorMessage
    {
        [JsonProperty("time")]
        public string Time { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("rs_code")]
        public string RsCode { get; set; }
    }
}
