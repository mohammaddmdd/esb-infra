using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.Evaluate.Models.SubModels
{
    public class DataResponse
    {
        [JsonProperty("requestTrackingToken")]
        public string RequestTrackingToken { get; set; }
    }
}
