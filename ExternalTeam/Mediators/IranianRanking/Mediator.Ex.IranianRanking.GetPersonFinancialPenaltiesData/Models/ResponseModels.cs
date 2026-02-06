using Mediator.Ex.IranianRanking.GetPersonFinancialPenaltiesData.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetPersonFinancialPenaltiesData.Models
{
    public class Response
    {
        [JsonProperty("data")]
        public DataResponse Data { get; set; }

        [JsonProperty("message")]
        public Dictionary<string, string> Message { get; set; }

        [JsonProperty("messageList")]
        public List<string> MessageList { get; set; }

        [JsonProperty("total")]
        public object Total { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }
    }
}
