namespace Mediator.Ex.IranianRanking.GetBasicReport.Models.SubModels
{
    public class ContractsSumWithRoleTypeResponse
    {
        public string Currency { get; set; }

        public string CurrencyCode { get; set; }

        public decimal? OutstandingAmount { get; set; }

        public decimal? OverdueAmount { get; set; }

        public long? InProgressContractsCount { get; set; }

        public long? TerminatedContractsCount { get; set; }

        public decimal? TotalAmount { get; set; }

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

        public static ContractsSumWithRoleTypeResult Create(ContractsSumWithRoleTypeResponse contacts)
        {
            if (contacts == null) return null;
            return new ContractsSumWithRoleTypeResult
            {
                
                Currency = contacts.Currency,
                CurrencyCode = contacts.CurrencyCode,
                InProgressContractsCount = contacts.InProgressContractsCount,
                TerminatedContractsCount = contacts.TerminatedContractsCount,
                OutstandingAmount = contacts.OutstandingAmount,
                OverdueAmount = contacts.OverdueAmount,
                TotalAmount = contacts.TotalAmount,
                RoleType = contacts.RoleType
            };
        }
    }
}
