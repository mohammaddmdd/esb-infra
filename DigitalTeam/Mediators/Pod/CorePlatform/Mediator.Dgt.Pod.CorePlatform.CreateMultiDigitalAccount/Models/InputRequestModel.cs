using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.CreateMultiDigitalAccount.Models
{
    public class InputRequest
    {
        public string UserId { get; set; }

        public string NationalCode { get; set; }

        public string PasargadCustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string AccountTypeCode { get; set; }
        
        public int? Amount { get; set; }

        public string CurrencyCode { get; set; }

        public string SrcTransferDepositNumber { get; set; }
    }
}