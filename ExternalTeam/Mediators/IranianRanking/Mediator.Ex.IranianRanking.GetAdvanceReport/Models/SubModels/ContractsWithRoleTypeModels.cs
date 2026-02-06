using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetAdvanceReport.Models.SubModels
{
    #region Response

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

    #endregion

    #region Result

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
            if (response is null)
                return null;

            return new ContractsWithRoleTypeResult()
            {
                RoleType= response.RoleType,
                Currency = response.Currency,
                CurrencyCode= response.CurrencyCode,
                OverdueAmount = response.OverdueAmount,
                OrganizationId= response.OrganizationId,
                TypeOfFinancing = response.TypeOfFinancing,
                OrganizationName = response.OrganizationName,
                OutstandingAmount = response.OutstandingAmount,
                TypeOfFinancingCode= response.TypeOfFinancingCode,
                OrganizationNameCode= response.OrganizationNameCode,
                TerminatedContractsCount = response.TerminatedContractsCount,
                InProgressContractsCount = response.InProgressContractsCount,
                TotalAmount = response.TotalAmount
            };
        }
    }

    #endregion
}
