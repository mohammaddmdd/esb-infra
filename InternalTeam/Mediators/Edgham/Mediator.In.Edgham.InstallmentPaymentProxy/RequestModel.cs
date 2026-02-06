using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Edgham.InstallmentPaymentProxy
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "WhiteList(SEPAH,ANSAR,KOWSAR,MEHR_E_EGHTESAD,GHAVAMIN,HEKMAT_E_IRANIAN,SEPAH_DOTIN);NonEmptyString=>2941")]
        public string BankName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string SourceDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ContractNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>2941")]
        public string Amount { get; set; }

        public string InstallmentCount { get; set; } //sep
        public string InstallmentNumber { get; set; } //sep
        public string BranchCode { get; set; } //sep

        public string DesDepositNumber { get; set; }

        public string SourceDepositType { get; set; }

        public string DesDepositType { get; set; }
        public List<Detail> SystemMetaData { get; set; }


    }

    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}