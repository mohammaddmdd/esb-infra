using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.TavanirLastBillImage.Models.ResponseModels
{
    public class ResponseProviderLastBillImage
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
        public ResponseLastBillImage Data { get; set; }

        [JsonProperty("error")]
        public List<ResponseError> Error { get; set; }

        

    }
}
