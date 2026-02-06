using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.TavanirLastBillImage.Models.ResponseModels
{
    public class ResponseInnerResult
    {
        [JsonProperty("statusCode")]
        public long? StatusCode { get; set; }

        [JsonProperty("result")]
        public ResponseProviderLastBillImage Result { get; set; }

    }
}
