

using Newtonsoft.Json;

namespace Mediator.Ex.Karafarin.MultipleSendSms.Models.SubModels
{
    public class ErrorDetails
    {
        [JsonProperty("timeStamp")]
        public string TimeStamp { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("exception")]
        public string Exception { get; set; }

        [JsonProperty("details")]
        public string Details { get; set; }
    }
}
