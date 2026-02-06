namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResultModels
{
    public class LoanBankDetailInfoSrv
    {
        public string EconomicalSectionCode { get; set; }
        public long? Amount { get; set; }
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

        public static LoanBankDetailInfoSrv Set(ResponseResultModels.LoanBankDetailInfoSrv loanBank)
        {
            if (loanBank == null)
                return null;

            return new LoanBankDetailInfoSrv()
            {
                Amount = loanBank.Amount,
                ApprovalReference = loanBank.ApprovalReference,
                ConsumptionPlaceCode = loanBank.ConsumptionPlaceCode,
                Duration = loanBank.Duration,
                EconomicalSectionCode = loanBank.EconomicalSectionCode,
                IsicEconomicalSection = loanBank.IsicEconomicalSection,
                IsicSubEconomicalSection = loanBank.IsicSubEconomicalSection,
                LoanTypeCode = loanBank.LoanTypeCode,
                MinimumTotalGrantAmount = loanBank.MinimumTotalGrantAmount,
                ReasonTypeCode = loanBank.ReasonTypeCode,
                ResourceCode = loanBank.ResourceCode,
                SanctionDuration = loanBank.SanctionDuration,
                SpecialSanctionNumber = loanBank.SpecialSanctionNumber,
                UseType = loanBank.UseType
            };
        }
    }
}