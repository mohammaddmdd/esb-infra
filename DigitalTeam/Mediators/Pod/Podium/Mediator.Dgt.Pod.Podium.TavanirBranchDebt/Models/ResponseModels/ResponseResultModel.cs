using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.TavanirBranchDebt.Models.ResponseModels
{
    public class ResponseResult
    {
        [JsonProperty("statusCode")]
        public long? StatusCode { get; set; }

        [JsonProperty("result")]
        public string Result { get; set; } //ResponseInnerResult
    }
}
