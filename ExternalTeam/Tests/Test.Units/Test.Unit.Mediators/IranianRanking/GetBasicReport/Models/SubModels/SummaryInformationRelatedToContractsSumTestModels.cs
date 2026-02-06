namespace Test.Unit.Mediators.IranianRanking.GetBasicReport.Models.SubModels
{
    public class SummaryInformationRelatedToContractsSumResponseTest
    {
        public string Currency { get; set; }
        public decimal? OutstandingAmount { get; set; }
        public decimal? OverdueAmount { get; set; }
        public long? InProgressContractsCount { get; set; }
        public long? TerminatedContractsCount { get; set; }
    }
    public class SummaryInformationRelatedToContractsSumResultTest
    {
        public string Currency { get; set; }
        public decimal? OutstandingAmount { get; set; }
        public decimal? OverdueAmount { get; set; }
        public long? InProgressContractsCount { get; set; }
        public long? TerminatedContractsCount { get; set; }

        internal static SummaryInformationRelatedToContractsSumResultTest Create(SummaryInformationRelatedToContractsSumResponseTest model)
        {
            if (model == null) return null;
            return new SummaryInformationRelatedToContractsSumResultTest
            {
                Currency = model.Currency,
                InProgressContractsCount = model.InProgressContractsCount,
                OutstandingAmount = model.OutstandingAmount,
                OverdueAmount = model.OverdueAmount,
                TerminatedContractsCount = model.TerminatedContractsCount,
            };
        }
    }
}
