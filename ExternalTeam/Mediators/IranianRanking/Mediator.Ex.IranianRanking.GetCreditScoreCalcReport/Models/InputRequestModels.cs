using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.IranianRanking.GetCreditScoreCalcReport.Models
{
    public class InputRequest
    {
        /// <summary>
        /// کد پیگیری و دریافت استعلام	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestTrackingToken { get; set; }
    }
}
