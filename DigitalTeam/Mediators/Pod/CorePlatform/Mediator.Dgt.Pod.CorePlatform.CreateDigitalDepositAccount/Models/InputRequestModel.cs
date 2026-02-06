using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.CreateDigitalDepositAccount.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه کاربری متصل به کلاینت مجاز
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string UserId { get; set; }
    }
}