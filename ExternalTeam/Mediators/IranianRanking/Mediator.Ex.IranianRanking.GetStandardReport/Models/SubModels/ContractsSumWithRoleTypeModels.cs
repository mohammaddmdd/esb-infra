using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetStandardReport.Models.SubModels
{
    public class ContractsSumWithRoleTypeResponse
    {
        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }

        [JsonProperty("outstandingAmount")]
        public decimal? OutstandingAmount { get; set; }

        [JsonProperty("overdueAmount")]
        public decimal? OverdueAmount { get; set; }

        [JsonProperty("inProgressContractsCount")]
        public long? InProgressContractsCount { get; set; }

        [JsonProperty("terminatedContractsCount")]
        public long? TerminatedContractsCount { get; set; }

        [JsonProperty("totalAmount")]
        public decimal? TotalAmount { get; set; }

        [JsonProperty("roleType")]
        public string RoleType { get; set; }
    }

    public class ContractsSumWithRoleTypeResult
    {
        public string Currency { get; set; }

        public string CurrencyCode { get; set; }

        public decimal? OutstandingAmount { get; set; }

        public decimal? OverdueAmount { get; set; }

        public long? InProgressContractsCount { get; set; }

        public long? TerminatedContractsCount { get; set; }

        public decimal? TotalAmount { get; set; }

        public string RoleType { get; set; }

        public static ContractsSumWithRoleTypeResult Set(ContractsSumWithRoleTypeResponse response)
        {
            if (response == null)
                return null;

            return new ContractsSumWithRoleTypeResult()
            {
                Currency = response.Currency,
                CurrencyCode = response.CurrencyCode,
                OutstandingAmount = response.OutstandingAmount,
                OverdueAmount = response.OverdueAmount,
                InProgressContractsCount = response.InProgressContractsCount,
                TerminatedContractsCount = response.TerminatedContractsCount,
                TotalAmount = response.TotalAmount,
                RoleType = response.RoleType
            };
        }
    }
}
