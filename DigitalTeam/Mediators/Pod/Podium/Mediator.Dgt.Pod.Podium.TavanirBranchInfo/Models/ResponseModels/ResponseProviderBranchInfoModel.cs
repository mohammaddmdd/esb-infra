using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.TavanirBranchInfo.Models.ResponseModels
{
    public class ResponseProviderBranchInfo
    {
        [JsonProperty("TimeStamp")]
        public string TimeStamp { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("SessionKey")]
        public string SessionKey { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("data")]
        public ResponseBranchInfo Data { get; set; }

        [JsonProperty("error")]
        public List<ResponseError> Error { get; set; }



    }
}
