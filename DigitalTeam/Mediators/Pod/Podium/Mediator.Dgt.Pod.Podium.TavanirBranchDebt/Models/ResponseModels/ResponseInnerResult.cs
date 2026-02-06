using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.TavanirBranchDebt.Models.ResponseModels
{
    public class ResponseInnerResult
    {
        [JsonProperty("statusCode")]
        public long? StatusCode { get; set; }

        [JsonProperty("result")]
        public ResponseProviderBranchDebt Result { get; set; }

    }
}
