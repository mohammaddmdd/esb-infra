using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Cms.InsertCreditTransactionRequest
{
    public class RequestModel
    {
        public string CardPAN { get; set; }

        [JsonProperty(Required = Required.Always)]
        public decimal Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TrxRequestIfxType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TerminalType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string TerminalId { get; set; }

        public string DestCardPAN { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string BankId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionTime { get; set; }
        
        public bool IsReverse { get; set; }

        public string FileNumber { get; set; }

        public string TransactionRefNumber { get; set; }

        public string MainTransactionDate { get; set; }

        public string MainTransactionCounter { get; set; }

        public string MainTransactionType { get; set; }

        public string MainTransactionIssuerBank { get; set; }

        public string MainTransactionReceiverBank { get; set; }

        public string TransactionSequenceCounter { get; set; }
    }
}
