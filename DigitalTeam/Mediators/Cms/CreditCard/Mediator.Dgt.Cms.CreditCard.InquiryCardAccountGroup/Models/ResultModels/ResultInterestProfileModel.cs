using Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResultModels
{
    public class ResultInterestProfile
    {
        public bool? Enabled { get; set; }

        public bool? CreditInterestEnabled { get; set; }

        public bool? SurchargeAndLtIntEnabled { get; set; }

        public string Description { get; set; }

        public string ApplyDate { get; set; }

        public string ExpirationDate { get; set; }

        public string CreditInterestFormula { get; set; }

        public string SurchargeFormula { get; set; }

        public bool? InterestOverCredit { get; set; }

        public bool? InterestOverFee { get; set; }

        public bool? InterestOverCreditInterest { get; set; }

        public bool? InterestOverSurcharge { get; set; }

        public decimal? InterestRate { get; set; }

        public long? EndCalcCrInterestType { get; set; }

        public string EndCalcCrInterestTypeDescription { get; set; }

        public decimal? SurchargeRate { get; set; }

        public decimal? LateInterestRate { get; set; }

        public long? AghdType { get; set; }

        public bool? InstallmentOverCycleInterest { get; set; }

        public bool? InstallmentOverDueInterest { get; set; }

        public decimal? MinInstallmentAmount { get; set; }

        public string MinInstallmentAmountName { get; set; }

        public string InstallmentTypeName { get; set; }

        public long? MaxInstallmentCount { get; set; }

        public string MaxInstallmentCountName{ get; set; }

        public long? FirstInstallmentCycleCnt { get; set; }

        public string FirstInstallmentCycleCntName { get; set; }

        public long? InstallmentType { get; set; }

        public long? Code { get; set; }

        public static ResultInterestProfile Create(ResponseInterestProfile data)
        {
            if (data is null)
                return null;

            return new ResultInterestProfile()
            {
                Code = data.Code,
                Description = data.Desc,
                AghdType = data.AghdType,
                ApplyDate = data.ApplyDate,
                CreditInterestEnabled = data.CreditInterestEnabled,
                CreditInterestFormula = data.CreditInterestFormulaStr,
                Enabled = data.Enabled,
                EndCalcCrInterestType = data.EndCalcCrInterestType,
                EndCalcCrInterestTypeDescription = data.EndCalcCrInterestTypeStr,
                ExpirationDate = data.ExpirationDate,
                FirstInstallmentCycleCntName = data.FirstInstallmentCycleCntStr,
                InstallmentOverCycleInterest = data.InstallmentOverCycleInterest,
                InstallmentOverDueInterest = data.InstallmentOverDueInterest,
                InstallmentTypeName = data.InstallmentTypeStr,
                InterestOverCredit = data.InterestOverCredit,
                InterestOverCreditInterest = data.InterestOverCreditInterest,
                InterestOverFee = data.InterestOverFee,
                InterestOverSurcharge = data.InterestOverSurcharge,
                InterestRate = data.InterestRate,
                LateInterestRate = data.LateInterestRate,
                MaxInstallmentCount = data.MaxInstallmentCount,
                MaxInstallmentCountName = data.MaxInstallmentCountStr,
                MinInstallmentAmountName = data.MinInstallmentAmountStr,
                SurchargeAndLtIntEnabled = data.SurchargeAndLtIntEnabled,
                SurchargeFormula = data.SurchargeFormulaStr,
                SurchargeRate = data.SurchargeRate,
                MinInstallmentAmount = data.MinInstallmentAmount,
                InstallmentType = data.InstallmentType,
                FirstInstallmentCycleCnt = data.FirstInstallmentCycleCnt
            };
        }
    }
}
