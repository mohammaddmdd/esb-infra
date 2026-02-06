using Mediator.Ex.IranianRanking.AvailableInquiries.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.AvailableInquiries.Models
{
    public class Response
    {
        [JsonProperty("messageList")]
        public List<string> MessageList { get; set; }

        [JsonProperty("total")]
        public long? Total { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("data")]
        public DataResponse Data { get; set; }
    }
}
