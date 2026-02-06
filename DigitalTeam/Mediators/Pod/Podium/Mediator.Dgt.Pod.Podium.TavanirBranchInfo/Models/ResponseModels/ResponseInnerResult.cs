using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.TavanirBranchInfo.Models.ResponseModels
{
    public class ResponseInnerResult
    {
        [JsonProperty("statusCode")]
        public long? StatusCode { get; set; }

        [JsonProperty("result")]
        public ResponseProviderBranchInfo Result { get; set; }

    }
}
