using Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResultModels
{
    public class ResultFacilityProfile
    {
        public string Description { get; set; }

        public string TopicCode { get; set; }

        public string EconomicSecCode { get; set; }

        public long? DefaultInstallmentsCount { get; set; }

        public string SubEconomicSecCode { get; set; }

        public string AghdName { get; set; }

        public string ApprovalRef { get; set; }

        public string AghdCode { get; set; }

        public decimal? InstallmentMinAmt { get; set; }

        public string InstallmentMinAmtDescription { get; set; }

        public bool? FacilityOverCredit { get; set; }

        public bool? FacilityOverFee { get; set; }

        public bool? FacilityOverCycleInterest { get; set; }

        public bool? FacilityOverDueInterest { get; set; }

        public long? InstallmentPeriod { get; set; }

        public long? FirstInstallmentPeriod { get; set; }

        public string PaymentTopicCode { get; set; }

        public long? FirstInstallmentPeriodCycleType { get; set; }

        public string ResourceCode { get; set; }

        public string ReasonTypeCode { get; set; }

        public long? GrantLoanEffectiveDateType { get; set; }

        public long? GrantType { get; set; }

        public List<long?> SpecialGrantInstallmentsCounts { get; set; }

        public List<decimal?> SpecialGrantInterestRates { get; set; }

        public long? Code { get; set; }

        public long? FacilityCreationType { get; set; }

        public decimal? FacilityInterestRate { get; set; }

        public string FacilityInterestFormula { get; set; }

        public string InstallmentInterestFormula { get; set; }

        public string InstallmentFormula { get; set; }

        public List<ResultFacilityInstallmentInterval> FacilityInstallmentInterval { get; set; }

        public static ResultFacilityProfile Create(ResponseFacilityProfile data)
        {
            if (data is null)
                return null;

            return new ResultFacilityProfile()
            {
                TopicCode = data.TopicCode,
                AghdCode = data.AghdCode,
                AghdName = data.AghdName,
                ApprovalRef = data.ApprovalRef,
                Code = data.Code,
                DefaultInstallmentsCount = data.DefaultInstallmentsCount,
                Description = data.Desc,
                EconomicSecCode = data.EconomicSecCode,
                FacilityCreationType = data.FacilityCreationType,
                FacilityInstallmentInterval = data.FacilityInstallmentIntervalVos?.Select(ResultFacilityInstallmentInterval.Create).ToList(),
                FacilityInterestFormula = data.FacilityInterestFormulaStr,
                FacilityInterestRate = data.FacilityInterestRate,
                FacilityOverCredit = data.FacilityOverCredit,
                FacilityOverCycleInterest = data.FacilityOverCycleInterest,
                FacilityOverDueInterest = data.FacilityOverDueInterest,
                FacilityOverFee = data.FacilityOverFee,
                FirstInstallmentPeriod = data.FirstInstallmentPeriod,
                FirstInstallmentPeriodCycleType = data.FirstInstallmentPeriodCycleType,
                GrantLoanEffectiveDateType = data.GrantLoanEffectiveDateType,
                GrantType = data.GrantType,
                InstallmentFormula = data.InstallmentFormulaStr,
                InstallmentInterestFormula = data.InstallmentInterestFormulaStr,
                InstallmentMinAmt = data.InstallmentMinAmt,
                InstallmentMinAmtDescription = data.InstallmentMinAmtStr,
                InstallmentPeriod = data.InstallmentPeriod,
                PaymentTopicCode = data.PaymentTopicCode,
                ReasonTypeCode = data.ReasonTypeCode,
                ResourceCode = data.ResourceCode,
                SpecialGrantInstallmentsCounts = data.SpecialGrantInstallmentsCounts,
                SpecialGrantInterestRates = data.SpecialGrantInterestRates,
                SubEconomicSecCode = data.SubEconomicSecCode
            };
        }
    }
}
