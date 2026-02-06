using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SubjectInvoiceId { get; set; }

        public int? Offset { get; set; }

        public int? Size { get; set; }

        public string CreditorId { get; set; }
    }
}
