using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.Podium.TavanirLastBillImage.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه قبض
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BillIdentifier { get; set; }

        /// <summary>
        /// شماره تلفن همراه ثبت شده به همراه شناسه قبض
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string MobileNumber { get; set; }
    }
}
