using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Edgham.Kowsar.InstallmentPayment.Models
{
    public class RequestModel : CoreEdghamRequest
    {
        public string TransactionId { get; set; }
        public string InstallmentCount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "WhiteList(SEPAH,ANSAR,KOWSAR,MEHR_E_EGHTESAD,GHAVAMIN,HEKMAT_E_IRANIAN,SEPAH_DOTIN);NonEmptyString=>2941")]
        public string BankName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ContractNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>2941")]
        public string Amount { get; set; }

    }
}
