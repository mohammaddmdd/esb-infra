using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.GetLoans.Models
{
    public class SuccessResponseModel
    {
        [JsonProperty("kind")]
        public string Kind { get; set; }

        [JsonProperty("startDate")]
        public string StartDate { get; set; }

        [JsonProperty("endDate")]
        public string EndDate { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("stateNumber")]
        public int StateNumber { get; set; }

        [JsonProperty("mainAmount")]
        public AmountData MainAmount { get; set; }

        [JsonProperty("remainAmount")]
        public AmountData RemainAmount { get; set; }

        [JsonProperty("nextDateOfInstallment")]
        public string NextDateOfInstallment { get; set; }

        [JsonProperty("customerNumber")]
        public string CustomerNumber { get; set; }

        [JsonProperty("startDateObject")]
        public string StartDateObject { get; set; }

        [JsonProperty("endDateObject")]
        public string EndDateObject { get; set; }

        [JsonProperty("loanState")]
        public int LoanState { get; set; }

        [JsonProperty("isPaid")]
        public bool IsPaid { get; set; }

        [JsonProperty("number")]
        public string Number { get; set; }

        [JsonProperty("respiteSerial")]
        public string RespiteSerial { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("customerName")]
        public string CustomerName { get; set; }
    }

    public class AmountData
    {
        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }

        [JsonProperty("currencyIsoCode")]
        public string CurrencyIsoCode { get; set; }

        [JsonProperty("currencyName")]
        public string CurrencyName { get; set; }

        [JsonProperty("blockedAmount")]
        public string BlockedAmount { get; set; }

        [JsonProperty("interestBlockedAmount")]
        public string InterestBlockedAmount { get; set; }
    }
}
