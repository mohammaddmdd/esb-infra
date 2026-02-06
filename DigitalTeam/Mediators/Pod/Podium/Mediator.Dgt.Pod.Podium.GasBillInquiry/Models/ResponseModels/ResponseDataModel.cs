using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.GasBillInquiry.Models.ResponseModels
{
    public class ResponseData
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("statusCode")]
        public int? StatusCode { get; set; }
    }
}
