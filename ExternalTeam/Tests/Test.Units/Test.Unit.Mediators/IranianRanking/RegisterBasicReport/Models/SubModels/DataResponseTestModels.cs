using Newtonsoft.Json;

namespace Test.Unit.Mediators.IranianRanking.RegisterBasicReport.Models.SubModels
{
    public class DataResponseTest
    {
        [JsonProperty("requestTrackingToken")]
        public string RequestTrackingToken { get; set; }
    }
}
