using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.TavanirBranchDebt.Models.ResponseModels
{
    public class ResponseProviderBranchDebt
    {
        [JsonProperty("Date")]
        public string TimeStamp { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("SessionKey")]
        public string SessionKey { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("data")]
        public ResponseBranchDebt Data { get; set; }

        [JsonProperty("error")]
        public List<ResponseError> Error { get; set; }



    }
}
