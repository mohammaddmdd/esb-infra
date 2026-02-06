using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;

namespace Mediator.Ex.Iran.Insurance.InstallmentStatusInquiry.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public decimal ReferenceId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string ControlCode { get; set; }

        public string BankCode { get; set; }
    }
}
