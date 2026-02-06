using Newtonsoft.Json;
namespace Test.Unit.Mediators.Cms.CreditCard.CreditTransactionRequestInfo.Builders.ResponseModelBuilder
{
    public class Response
    {
        [JsonProperty("serviceRsCode")]
        public int? ServiceRsCode { get; set; }

        [JsonProperty("serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }

        [JsonProperty("transactionDate")]
        public string TransactionDate { get; set; }

        [JsonProperty("transactionTime")]
        public string TransactionTime { get; set; }

        [JsonProperty("transactionSequenceCounter")]
        public string TransactionSequenceCounter { get; set; }

        [JsonProperty("trxRequestIfxType")]
        public int? TrxRequestIfxType { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("bankId")]
        public string BankId { get; set; }

        [JsonProperty("terminalId")]
        public string TerminalId { get; set; }

        [JsonProperty("cardPAN")]
        public string CardPan { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
