using Newtonsoft.Json;
using System.Xml.Serialization;

namespace Mediator.In.SSO.SubmitDigitalSignature.Models
{
    public class ResponseModel
    {
        [JsonProperty("error_message")]
        public ErrorMessage ErrorMessage { get; set; }

        [JsonProperty("rs_code")]
        public string RSCode { get; set; }
    }

    public class ErrorMessage
    {
        [JsonProperty("time")]
        public string Time { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}