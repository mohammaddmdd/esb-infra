using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.IranianRanking.GetLastStatusOfBouncedCheque.Models
{
    public class InputRequest
    {
        /// <summary>
        ///  شماره یا شناسه ملی	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string NationalCode { get; set; }

        /// <summary>
        /// کد پیگیری و دریافت استعلام	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestTrackingToken { get; set; }
    }
}
