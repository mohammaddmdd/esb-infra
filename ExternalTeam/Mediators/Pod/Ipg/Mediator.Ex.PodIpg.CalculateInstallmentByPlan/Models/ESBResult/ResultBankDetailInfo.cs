namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultBankDetailInfo
    {
        public string EconomicalSectionCode { get; set; }
        public long? Amount { get; set; }//Oh Oh
        public long? Duration { get; set; }
        public string SpecialSanctionNumber { get; set; }
        public string ApprovalReference { get; set; }
        public long? SanctionDuration { get; set; }
        public string ReasonTypeCode { get; set; }
        public long? ResourceCode { get; set; }
        public long? UseType { get; set; }
        public long? ConsumptionPlaceCode { get; set; }
        public string IsicEconomicalSection { get; set; }
        public string IsicSubEconomicalSection { get; set; }
        public string LoanTypeCode { get; set; }
        public long? MinimumTotalGrantAmount { get; set; }
    }
}
