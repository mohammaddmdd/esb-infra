using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.InsertVosoliSeta.Models.ResponseModels
{
    public class ResponseInnerResult
    {
        [JsonProperty("resultCode")]
        public int? ResultCode { get; set; }

        [JsonProperty("resultMsg")]
        public string ResultMessage { get; set; }

        [JsonProperty("data")]
        public ResponseBillInfo Data { get; set; }

    }
}
