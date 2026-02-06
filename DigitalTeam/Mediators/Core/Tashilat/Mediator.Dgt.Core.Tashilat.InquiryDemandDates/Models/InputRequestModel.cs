using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Core.Tashilat.InquiryDemandDates.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شماره پرونده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string FileNumber { get; set; }
    }
}
