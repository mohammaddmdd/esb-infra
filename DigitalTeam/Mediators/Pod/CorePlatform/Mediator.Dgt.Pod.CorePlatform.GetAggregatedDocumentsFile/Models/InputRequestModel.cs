using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.GetAggregatedDocumentsFile.Models
{
    public class InputRequest
    {
        /// <summary>
        /// تاریخ روز کاری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)=>1194")]
        public string WorkingDate { get; set; }
    }
}