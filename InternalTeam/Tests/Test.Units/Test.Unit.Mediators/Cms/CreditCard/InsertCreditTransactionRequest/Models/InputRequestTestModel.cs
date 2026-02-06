using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
namespace Test.Unit.Mediators.Cms.CreditCard.InsertCreditTransactionRequest.Models
{
    public class InputRequestTest
    {
        public string CardPAN { get; set; }

        [JsonProperty(Required = Required.Always)]
        public decimal Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TrxRequestIfxType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TerminalType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string TerminalId { get; set; }

        public string DestCardPAN { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string BankId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string TransactionDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string TransactionTime { get; set; }

        public bool IsReverse { get; set; }

        public string FileNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string TransactionRefNumber { get; set; }

        public string MainTransactionDate { get; set; }

        public string MainTransactionCounter { get; set; }

        public string MainTransactionType { get; set; }

        public string MainTransactionIssuerBank { get; set; }

        public string MainTransactionReceiverBank { get; set; }

        public string TransactionSequenceCounter { get; set; }
    }
}
