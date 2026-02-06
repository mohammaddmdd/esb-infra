using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetStandardReport.Models.SubModels
{
    public class ContractsWithRoleTypeResponse
    {
        [JsonProperty("organizationName")]
        public string OrganizationName { get; set; }

        [JsonProperty("organizationNameCode")]
        public string OrganizationNameCode { get; set; }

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

        [JsonProperty("typeOfFinancing")]
        public string TypeOfFinancing { get; set; }

        [JsonProperty("typeOfFinancingCode")]
        public string TypeOfFinancingCode { get; set; }

        [JsonProperty("totalAmount")]
        public decimal? TotalAmount { get; set; }

        [JsonProperty("organizationId")]
        public long? OrganizationId { get; set; }

        [JsonProperty("roleType")]
        public string RoleType { get; set; }
    }

    public class ContractsWithRoleTypeResult
    {
        public string OrganizationName { get; set; }

        public string OrganizationNameCode { get; set; }

        public string Currency { get; set; }

        public string CurrencyCode { get; set; }

        public long? InProgressContractsCount { get; set; }

        public long? TerminatedContractsCount { get; set; }

        public decimal? OutstandingAmount { get; set; }

        public decimal? OverdueAmount { get; set; }

        public string TypeOfFinancing { get; set; }

        public string TypeOfFinancingCode { get; set; }

        public decimal? TotalAmount { get; set; }

        public long? OrganizationId { get; set; }

        public string RoleType { get; set; }

        public static ContractsWithRoleTypeResult Set(ContractsWithRoleTypeResponse response)
        {
            if (response == null)
                return null;

            return new ContractsWithRoleTypeResult()
            {
                OrganizationName = response.OrganizationName,
                OrganizationNameCode = response.OrganizationNameCode,
                Currency = response.Currency,
                CurrencyCode = response.CurrencyCode,
                InProgressContractsCount = response.InProgressContractsCount,
                TerminatedContractsCount    = response. TerminatedContractsCount,
                OutstandingAmount = response.OutstandingAmount,
                OverdueAmount = response.OverdueAmount,
                TypeOfFinancing = response.TypeOfFinancing,
                TypeOfFinancingCode = response.TypeOfFinancingCode,
                TotalAmount = response.TotalAmount,
                OrganizationId = response.OrganizationId,
                RoleType = response.RoleType
            };
        }
    }
}
