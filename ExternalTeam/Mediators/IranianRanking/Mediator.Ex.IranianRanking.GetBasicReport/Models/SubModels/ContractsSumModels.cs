namespace Mediator.Ex.IranianRanking.GetBasicReport.Models.SubModels
{
    public class ContractsSumResponse
    {
        public string Currency { get; set; }

        public decimal? OutstandingAmount { get; set; }

        public decimal? OverdueAmount { get; set; }

        public long? InProgressContractsCount { get; set; }

        public long? TerminatedContractsCount { get; set; }
    }
    public class ContractsSumResult
    {
        public string Currency { get; set; }

        public decimal? OutstandingAmount { get; set; }

        public decimal? OverdueAmount { get; set; }

        public long? InProgressContractsCount { get; set; }

        public long? TerminatedContractsCount { get; set; }

        public static ContractsSumResult Create(ContractsSumResponse model)
        {
            if (model == null) return null;
            return new ContractsSumResult
            {
                Currency = model.Currency,
                OverdueAmount = model.OverdueAmount,
                OutstandingAmount = model.OutstandingAmount,
                InProgressContractsCount = model.InProgressContractsCount,
                TerminatedContractsCount = model.TerminatedContractsCount,
            };
        }
    }
}
