using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetStandardReport.Models.SubModels
{
    #region Response
    public class SummaryInformationRelatedToContractResponse
    {
        [JsonProperty("organizationName")]
        public string OrganizationName { get; set; }

        //[JsonProperty("organizationNameCode")]
        //public string OrganizationNameCode { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; }

        //[JsonProperty("currencyCode")]
        //public string CurrencyCode { get; set; }

        [JsonProperty("inProgressContractsCount")]
        public long? InProgressContractsCount { get; set; }

        [JsonProperty("terminatedContractsCount")]
        public long? TerminatedContractsCount { get; set; }

        [JsonProperty("outstandingAmount")]
        public decimal? OutstandingAmount { get; set; }

        [JsonProperty("overdueAmount")]
        public decimal? OverdueAmount { get; set; }

        [JsonProperty("typeOfFinancing")]
        public string TypeOfFinancing { get; set; }

        //[JsonProperty("typeOfFinancingCode")]
        //public string TypeOfFinancingCode { get; set; }
    }
    #endregion

    #region Result
    public class SummaryInformationRelatedToContractResult
    {
        public string OrganizationName { get; set; }
        public string Currency { get; set; }
        public long? InProgressContractsCount { get; set; }
        public long? TerminatedContractsCount { get; set; }
        public decimal? OutstandingAmount { get; set; }
        public decimal? OverdueAmount { get; set; }
        public string TypeOfFinancing { get; set; }

        public static SummaryInformationRelatedToContractResult Set(SummaryInformationRelatedToContractResponse response)
        {
            if (response is null)
                return null;

            return new SummaryInformationRelatedToContractResult()
            {
                OverdueAmount = response.OverdueAmount,
                Currency = response.Currency,
                InProgressContractsCount = response.InProgressContractsCount,
                OrganizationName = response.OrganizationName,
                OutstandingAmount = response.OutstandingAmount,
                TerminatedContractsCount = response.TerminatedContractsCount,
                TypeOfFinancing = response.TypeOfFinancing
            };
        }
    }
    #endregion
}
