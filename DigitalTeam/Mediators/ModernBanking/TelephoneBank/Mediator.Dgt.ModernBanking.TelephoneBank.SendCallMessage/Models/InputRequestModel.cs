using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.SendCallMessage.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شماره تماس
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DestinationPhoneNumber { get; set; }

        /// <summary>
        /// نوع پخش صدا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int StreamType { get; set; }
    }
}
