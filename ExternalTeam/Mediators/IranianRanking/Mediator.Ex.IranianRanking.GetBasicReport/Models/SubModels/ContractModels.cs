namespace Mediator.Ex.IranianRanking.GetBasicReport.Models.SubModels
{
    public class ContractResponse
    {
        public string OrganizationName { get; set; }

        public string Currency { get; set; }

        public long? InProgressContractsCount { get; set; }

        public long? TerminatedContractsCount { get; set; }

        public decimal? OutstandingAmount { get; set; }

        public decimal? OverdueAmount { get; set; }

        public string TypeOfFinancing { get; set; }
    }

    public class ContractResult
    {
        public string OrganizationName { get; set; }

        public string Currency { get; set; }

        public long? InProgressContractsCount { get; set; }

        public long? TerminatedContractsCount { get; set; }

        public decimal? OutstandingAmount { get; set; }

        public decimal? OverdueAmount { get; set; }

        public string TypeOfFinancing { get; set; }

        public static ContractResult Create(ContractResponse contacts)
        {
            if (contacts == null) return null;

            return new ContractResult
            {
                OrganizationName = contacts.OrganizationName,
                Currency = contacts.Currency,
                InProgressContractsCount = contacts.InProgressContractsCount,
                OutstandingAmount = contacts.OutstandingAmount,
                OverdueAmount = contacts.OverdueAmount,
                TerminatedContractsCount = contacts.TerminatedContractsCount,
                TypeOfFinancing = contacts.TypeOfFinancing
            };
        }
    }
}
