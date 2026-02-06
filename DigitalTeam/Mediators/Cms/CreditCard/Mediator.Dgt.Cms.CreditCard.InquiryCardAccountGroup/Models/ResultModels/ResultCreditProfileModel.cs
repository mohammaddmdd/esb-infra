using Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResultModels
{
    public class ResultCreditProfile
    {
        public string Description { get; set; }

        public decimal? CreditLimit { get; set; }

        public long? DueInterval { get; set; }

        public long? SettlementStatementDueInterval { get; set; }

        public long? RepairType { get; set; }

        public long? BillingCycleType { get; set; }

        public long? BillingCycleCount { get; set; }

        public long? CardAccountLifeCycleType { get; set; }

        public long? CardAccountLifeCycleCount { get; set; }

        public long? UnusedDueIntervalCycleType { get; set; }

        public long? UnusedDueIntervalCycleCount { get; set; }

        public long? ClearingDueIntervalCycleType { get; set; }

        public long? ClearingDueIntervalCycleCount { get; set; }

        public decimal? CreditLimitMin { get; set; }

        public decimal? CreditLimitMax { get; set; }

        public long? CardAccountLifeMaxCycleType { get; set; }

        public long? CardAccountLifeMaxCycleCount { get; set; }

        public long? CardAccountLifeMinCycleType { get; set; }

        public long? CardAccountLifeMinCycleCount { get; set; }

        public string CommitmentTopicCode { get; set; }

        public string EntezamiTopicCode { get; set; }

        public string InterestTopicCode { get; set; }

        public bool? IsMaknaProfile { get; set; }

        public long? FacAccCreationTimeType { get; set; }

        public long? FacilityAccountsMaxCount { get; set; }

        public string MainDebtorTopicCode { get; set; }

        public string FeeDebtorTopicCode { get; set; }

        public string InterestDebtorTopicCode { get; set; }

        public string CustCommitmentTopicCode { get; set; }

        public string SuspendDebtorTopicCode { get; set; }

        public string ExtraCreditTopicCode { get; set; }

        public string TarafeEntezamiTopicCode { get; set; }

        public long? MinGuaranteePercentage { get; set; }

        public string SurchargeTopicCode { get; set; }

        public string SurchargeDebtorTopicCode { get; set; }

        public long? AghdType { get; set; }

        public ResultFacilityProfile FacilityProfile { get; set; }

        public List<ResultDebitState> DebitStates { get; set; }

        public decimal? MinFacilityCreationAmt { get; set; }

        public string LateInterestTopicCode { get; set; }

        public string LateInterestDebtorTopicCode { get; set; }

        public long? CreditGrantType { get; set; }

        public string CreditGrantTypeDesc { get; set; }

        public string FacilityDuration { get; set; }

        public string ScorePercentage { get; set; }

        public string PropertiesOrPurchasedServicesTopicCode { get; set; }

        public List<ResultCreationProcess> SingleCreationProcesses { get; set; }

        public List<ResultCreationProcess> BatchCreationProcesses { get; set; }

        public long? Code { get; set; }

        public bool? UsingMacnaCode { get; set; }

        public string SuspendInterestTopicCode { get; set; }

        public string SusIntDebtorTopicCode { get; set; }

        public string FacilityInterestRateName { get; set; }

        public static ResultCreditProfile Create(ResponseCreditProfile data)
        {
            if (data is null)
                return null;

            return new ResultCreditProfile()
            {
                Code = data.Code,
                BillingCycleCount = data.BillingCycleCount,
                BillingCycleType = data.BillingCycleType,
                CardAccountLifeCycleCount = data.CardAccountLifeCycleCount,
                CardAccountLifeCycleType = data.CardAccountLifeCycleType,
                CardAccountLifeMaxCycleCount = data.CardAccountLifeMaxCycleCount,
                CardAccountLifeMaxCycleType = data.CardAccountLifeMaxCycleType,
                CardAccountLifeMinCycleCount = data.CardAccountLifeMinCycleCount,
                CardAccountLifeMinCycleType = data.CardAccountLifeMinCycleType,
                ClearingDueIntervalCycleCount = data.ClearingDueIntervalCycleCount,
                ClearingDueIntervalCycleType = data.ClearingDueIntervalCycleType,
                CommitmentTopicCode = data.CommitmentTopicCode,
                CreditGrantType = data.CreditGrantType,
                CreditGrantTypeDesc = data.CreditGrantTypeStr,
                CreditLimit = data.CreditLimit,
                CreditLimitMax = data.CreditLimitMax,
                CreditLimitMin = data.CreditLimitMin,
                CustCommitmentTopicCode = data.CustCommitmentTopicCode,
                DebitStates = data.DebitStates?.Select(ResultDebitState.Create).ToList(),
                Description = data.Desc,
                DueInterval = data.DueInterval,
                EntezamiTopicCode = data.EntezamiTopicCode,
                ExtraCreditTopicCode = data.ExtraCreditTopicCode,
                FacAccCreationTimeType = data.FacAccCreationTimeType,
                FacilityAccountsMaxCount = data.FacilityAccountsMaxCount,
                FacilityDuration = data.FacilityDurationStr,
                FacilityProfile = ResultFacilityProfile.Create(data.FacilityProfile),
                FeeDebtorTopicCode = data.FeeDebtorTopicCode,
                InterestDebtorTopicCode = data.InterestDebtorTopicCode,
                InterestTopicCode = data.InterestTopicCode,
                IsMaknaProfile = data.IsMaknaProfile,
                LateInterestDebtorTopicCode = data.LateInterestDebtorTopicCode,
                LateInterestTopicCode = data.LateInterestTopicCode,
                MainDebtorTopicCode = data.MainDebtorTopicCode,
                MinFacilityCreationAmt = data.MinFacilityCreationAmt,
                MinGuaranteePercentage = data.MinGuaranteePercentage,
                PropertiesOrPurchasedServicesTopicCode = data.PropertiesOrPurchasedServicesTopicCode,
                RepairType = data.RepairType,
                ScorePercentage = data.ScorePercentageStr,
                SettlementStatementDueInterval = data.SettlementStatementDueInterval,
                SingleCreationProcesses = data.SingleCreationProcesses?.Select(ResultCreationProcess.Create).ToList(),
                SurchargeDebtorTopicCode = data.SurchargeDebtorTopicCode,
                SurchargeTopicCode = data.SurchargeTopicCode,
                SusIntDebtorTopicCode = data.SusIntDebtorTopicCode,
                SuspendDebtorTopicCode = data.SuspendDebtorTopicCode,
                SuspendInterestTopicCode = data.SuspendInterestTopicCode,
                TarafeEntezamiTopicCode = data.TarafeEntezamiTopicCode,
                UnusedDueIntervalCycleCount = data.UnusedDueIntervalCycleCount,
                UnusedDueIntervalCycleType = data.UnusedDueIntervalCycleType,
                UsingMacnaCode = data.UsingMacnaCode,
                BatchCreationProcesses = data.BatchCreationProcesses?.Select(ResultCreationProcess.Create).ToList(),
                AghdType = data.AghdType,
                FacilityInterestRateName = data.FacilityInterestRateStr
            };
        }
    }
}
