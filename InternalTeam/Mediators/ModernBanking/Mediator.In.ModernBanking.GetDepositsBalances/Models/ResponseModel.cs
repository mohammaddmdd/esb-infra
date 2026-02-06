using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.GetDepositsBalances.Models
{
    public class ResponseModel
    {
        [JsonProperty("depositAmountInfos")]
        public DepositAmountInfo[] DepositAmountInfos { get; set; }

        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }

        [JsonProperty("isSuccess")]
        public bool IsSuccess { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("rsCode")]
        public int RsCode { get; set; }
    }

    public class DepositAmountInfo
    {
        [JsonProperty("currencyName")]
        public string CurrencyName { get; set; }

        [JsonProperty("currencyISOCode")]
        public string CurrencyISOCode { get; set; }

        [JsonProperty("currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("withdrawableAmount")]
        public string WithdrawableAmount { get; set; }
    }
}
