using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.VBank.BalanceDepositBroker.Models
{
    public class SuccessResponse
    {
        [JsonProperty("currentAmount")]
        public decimal? CurrentAmount { get; set; }

        [JsonProperty("currentWithdrawableAmount")]
        public decimal? CurrentWithdrawableAmount { get; set; }

        [JsonProperty("currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }

        [JsonProperty("currencyISOCode")]
        public string CurrencyISOCode { get; set; }

        [JsonProperty("currencyName")]
        public string CurrencyName { get; set; }
    }
}
