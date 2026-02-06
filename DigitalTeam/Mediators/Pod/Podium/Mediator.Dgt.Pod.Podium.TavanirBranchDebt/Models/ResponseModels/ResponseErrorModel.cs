using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.TavanirBranchDebt.Models.ResponseModels
{
    public class ResponseError
    {
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }

        [JsonProperty("errorMsg")]
        public string ErrorMsg { get; set; }
    }
}
