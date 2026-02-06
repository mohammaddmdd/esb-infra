using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.Podium.GasBillInquiry.Models
{
    public class InputRequest
    {
        /// <summary>
        ///شماره شناسایی مشترک گاز
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Key { get; set; }
    }
}
