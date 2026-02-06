using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetAdvanceReport.Models.SubModels
{
    #region Response
    public class SummaryInformationRelatedToContractsSumResponse
    {
        [JsonProperty("currency")]
        public string Currency { get; set; }        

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
    public class SummaryInformationRelatedToContractsSumResult
    {
        public string Currency { get; set; }
        public long? InProgressContractsCount { get; set; }
        public long? TerminatedContractsCount { get; set; }
        public decimal? OutstandingAmount { get; set; }
        public decimal? OverdueAmount { get; set; }

        public static SummaryInformationRelatedToContractsSumResult Set(SummaryInformationRelatedToContractsSumResponse response)
        {
            if (response == null)
                return null;

            return new SummaryInformationRelatedToContractsSumResult()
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
