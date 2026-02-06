using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.RegisterAdvanceReport.Models.SubModels
{
    public class DataResponse
    {
        /// <summary>
        /// کد پیگیری و دریافت استعلام
        /// </summary>
        [JsonProperty("requestTrackingToken")]
        public string RequestTrackingToken { get; set; }
    }
}
