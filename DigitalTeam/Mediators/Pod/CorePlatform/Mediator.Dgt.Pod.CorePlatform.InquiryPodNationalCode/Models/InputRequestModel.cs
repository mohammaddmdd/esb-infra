using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryPodNationalCode.Models
{
    public class InputRequest
    {

        /// <summary>
        /// شماره حساب یا شبا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DepositNumberOrIban { get; set; }

    }
}
