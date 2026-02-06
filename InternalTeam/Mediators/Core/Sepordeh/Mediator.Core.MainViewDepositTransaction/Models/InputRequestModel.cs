using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Core.MainViewDepositTransaction.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string DepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string FromDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string ToDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(0::)")]
        public int ResultCount { get; set; }

        public string Currencies { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Range(0::)")]
        public int? FirstIndex { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm:ss)")]
        public string FromTime { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm:ss)")]
        public string ToTime { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string FromTransactionAmount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ToTransactionAmount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string DebtorAmountFrom { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string DebtorAmountTo { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CreditorAmountFrom { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CreditorAmountTo { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string TransactionCount { get; set; }
    }
}
