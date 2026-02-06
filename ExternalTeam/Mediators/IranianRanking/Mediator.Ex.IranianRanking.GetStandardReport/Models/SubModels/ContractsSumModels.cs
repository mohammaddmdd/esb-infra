using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetStandardReport.Models.SubModels
{
    #region Response
    public class ContractsSumResponse
    {
        [JsonProperty("currency")]
        public string Currency { get; set; }

        //[JsonProperty("currencyCode")]
        //public string CurrencyCode { get; set; }

        [JsonProperty("outstandingAmount")]
        public decimal? OutstandingAmount { get; set; }

        [JsonProperty("overdueAmount")]
        public decimal? OverdueAmount { get; set; }

        [JsonProperty("inProgressContractsCount")]
        public long? InProgressContractsCount { get; set; }

        [JsonProperty("terminatedContractsCount")]
        public long? TerminatedContractsCount { get; set; }
    }
    #endregion

    #region Result
    public class ContractsSumResult
    {
        public string Currency { get; set; }
        public long? InProgressContractsCount { get; set; }
        public long? TerminatedContractsCount { get; set; }
        public decimal? OutstandingAmount { get; set; }
        public decimal? OverdueAmount { get; set; }

        public static ContractsSumResult Set(ContractsSumResponse response)
        {
            if (response == null)
                return null;

            return new ContractsSumResult()
            {
                Currency = response.Currency,
                TerminatedContractsCount = response.TerminatedContractsCount,
                OutstandingAmount = response.OutstandingAmount,
                InProgressContractsCount = response.InProgressContractsCount,
                OverdueAmount = response.OverdueAmount
            };
        }
    }
    #endregion
}
