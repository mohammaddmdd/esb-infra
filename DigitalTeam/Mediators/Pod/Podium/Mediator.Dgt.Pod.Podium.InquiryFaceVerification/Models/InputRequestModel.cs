using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Models
{
    public class InputRequest
    {
        /// <summary>
        ///شناسه یکتای درخواست
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Tracker { get; set; }
    }
}
