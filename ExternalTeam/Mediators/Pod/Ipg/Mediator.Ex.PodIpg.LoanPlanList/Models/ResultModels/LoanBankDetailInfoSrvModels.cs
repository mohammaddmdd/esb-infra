using Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models.ResultModels
{
    public class LoanBankDetailInfoSrvResult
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

        public static LoanBankDetailInfoSrvResult Set(LoanBankDetailInfoSrv response)
        {
            if (response == null)
                return null;

            return new LoanBankDetailInfoSrvResult
            {
                EconomicalSectionCode = response.EconomicalSectionCode,
                Amount = response.Amount,
                Duration = response.Duration,
                SpecialSanctionNumber = response.SpecialSanctionNumber,
                SanctionDuration = response.SanctionDuration,
                ReasonTypeCode = response.ReasonTypeCode,
                ResourceCode = response.ResourceCode,
                UseType = response.UseType,
                ConsumptionPlaceCode = response.ConsumptionPlaceCode,
                IsicEconomicalSection = response.IsicEconomicalSection,
                IsicSubEconomicalSection = response.IsicSubEconomicalSection,
                LoanTypeCode = response.LoanTypeCode,
                MinimumTotalGrantAmount = response.MinimumTotalGrantAmount,
                ApprovalReference = response.ApprovalReference
            };
        }
    }
}
