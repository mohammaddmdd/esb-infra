using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Bi.IssuedChequeReport.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CommitedDepositNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string ChequeAmountFrom { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string ChequeAmountTo { get; set; }
        public string ChequeSeri { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string ChequeSerialFrom { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string ChequeSerialTo { get; set; }
        public string SayadSerialNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")] 
        public string ChequeStateId { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ChequeDateFrom { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ChequeDateTo { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ChequeDepositDateFrom { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ChequeDepositDateTo { get; set; }

    }
}
