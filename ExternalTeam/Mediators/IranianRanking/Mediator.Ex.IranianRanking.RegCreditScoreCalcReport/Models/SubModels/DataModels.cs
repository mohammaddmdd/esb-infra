using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.RegCreditScoreCalcReport.Models.SubModels
{
    public class DataResponse
    {
        [JsonProperty("requestTrackingToken")]
        public string RequestTrackingToken { get; set; }
    }
}
