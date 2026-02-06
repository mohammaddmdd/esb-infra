using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetAdvanceReport.Models.SubModels
{
    #region Response

    public class ContractSumWithRoleTypeResponse
    {
        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }

        [JsonProperty("inProgressContractsCount")]
        public long? InProgressContractsCount { get; set; }

        [JsonProperty("terminatedContractsCount")]
        public long? TerminatedContractsCount { get; set; }

        [JsonProperty("outstandingAmount")]
        public decimal? OutstandingAmount { get; set; }

        [JsonProperty("overdueAmount")]
        public decimal? OverdueAmount { get; set; }

        [JsonProperty("totalAmount")]
        public decimal? TotalAmount { get; set; }

        [JsonProperty("roleType")]
        public string RoleType { get; set; }
    }

    #endregion

    #region Result

    public class ContractSumWithRoleTypeResult
    {
        public string Currency { get; set; }

        public string CurrencyCode { get; set; }

        public long? InProgressContractsCount { get; set; }

        public long? TerminatedContractsCount { get; set; }

        public decimal? OutstandingAmount { get; set; }

        public decimal? OverdueAmount { get; set; }

        public decimal? TotalAmount { get; set; }

        public string RoleType { get; set; }

        public static ContractSumWithRoleTypeResult Set(ContractSumWithRoleTypeResponse response)
        {
            if (response is null)
                return null;

            return new ContractSumWithRoleTypeResult()
            {
                RoleType = response.RoleType,
                Currency = response.Currency,
                CurrencyCode = response.CurrencyCode,
                OverdueAmount = response.OverdueAmount,
                OutstandingAmount = response.OutstandingAmount,
                TerminatedContractsCount = response.TerminatedContractsCount,
                InProgressContractsCount = response.InProgressContractsCount,
                TotalAmount = response.TotalAmount                
            };
        }
    }

    #endregion
}
