namespace Mediator.Ex.IranianRanking.GetBasicReport.Models.SubModels
{
    public class ContractWithRoleTypeResponse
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
    }

    public class ContractWithRoleTypeResult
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

        internal static ContractWithRoleTypeResult Create(ContractWithRoleTypeResponse contacts)
        {
            if (contacts == null) return null;
            return new ContractWithRoleTypeResult
            {
                InProgressContractsCount = contacts.InProgressContractsCount,
                TerminatedContractsCount = contacts.TerminatedContractsCount,
                OrganizationNameCode = contacts.OrganizationNameCode,
                TypeOfFinancingCode = contacts.TypeOfFinancingCode,
                OutstandingAmount = contacts.OutstandingAmount,
                OrganizationName = contacts.OrganizationName,
                TypeOfFinancing = contacts.TypeOfFinancing,
                OrganizationId = contacts.OrganizationId,
                OverdueAmount = contacts.OverdueAmount,
                CurrencyCode = contacts.CurrencyCode,
                TotalAmount = contacts.TotalAmount,
                Currency = contacts.Currency,
                RoleType = contacts.RoleType
            };
        }
    }
}
