using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Bi.ViewDepositTransaction.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string FromDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string ToDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;")]
        public string DepositNumber { get; set; }
        public string ResultCount { get; set; }
        public string Currencies { get; set; }
        public string FirstIndex { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm:ss)")]
        public string FromTime { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm:ss)")]
        public string ToTime { get; set; }
        public string FromTransactionAmount { get; set; }
        public string ToTransactionAmount { get; set; }
        public string DebtorAmountFrom { get; set; }
        public string DebtorAmountTo { get; set; }
        public string CreditorAmountFrom { get; set; }
        public string CreditorAmountTo { get; set; }
        public string TransactionCount { get; set; }

    }
}
