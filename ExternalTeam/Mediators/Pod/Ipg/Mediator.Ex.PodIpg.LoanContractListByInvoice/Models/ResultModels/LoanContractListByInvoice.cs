using Mediator.Ex.PodIpg.LoanContractListByInvoice.Extentions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResultModels
{
    public class LoanContractSrv
    {
        public long? Id { get; set; }
        public string CreationDate { get; set; }
        public string Guarantor { get; set; }
        public List<PlanListLoanPlanSrv> PlanList { get; set; }
        public LoanContractLoanGrantorSrv Grantor { get; set; }
        public decimal? CommissionRate { get; set; }
        public decimal? GuaranteedRate { get; set; }
        public decimal? AssuranceCreditUseRate { get; set; }
        public string VersionNumber { get; set; }
        public bool? LastVersion { get; set; }
        public bool? AllBusinessesPermitted { get; set; }
        public bool? AllProductsPermitted { get; set; }
        public bool? AllTerminalPermitted { get; set; }
        public List<PermittedBusinessSoftSrv> PermittedBusinessList { get; set; }
        public List<ProductShortSrv> PermittedProductList { get; set; }
        public List<ContactTypeSrv> PermittedContactTypeList { get; set; }
        public List<CmsTerminalSrv> PermittedTerminalList { get; set; }
        public decimal? LoanGrantorCeiling { get; set; }
        public string MaxBreathingPeriodType { get; set; }
        public long? MaxBreathingPeriodCount { get; set; }
        public DefaultPlanLoanPlanSrv DefaultPlan { get; set; }
        public string EndDate { get; set; }
        public OwnerUserSrv OwnerUser { get; set; }
        public List<string> InquiryNeededList { get; set; }
        public List<long> InquiryPriorities { get; set; }
        public bool? AutoPayInstallment { get; set; }
        public bool? SubscriptionVerificationNeeded { get; set; }
        public bool? RotativeCredit { get; set; }
        public LoanCreditCardContractInfoSrv CardContractInfoSrv { get; set; }
        public decimal? PrepaidRate { get; set; }
        public bool? RegisterInBank { get; set; }
        public long? RegisterInBankDuration { get; set; }
        public LoanBankDetailInfoSrv BankDetailInfoSrv { get; set; }
        public bool? PartialInstallmentPayment { get; set; }
        public LoanContractExtendInfoSrv ExtendInfo { get; set; }
        public decimal? GrantorSupplyAmount { get; set; }
        public string LinkForSendInSms { get; set; }
        public string SubscriptionFeeAccountNumber { get; set; }
        public string CommissionAccountNumber { get; set; }
        public string CommissionPayTime { get; set; }
        public string Name { get; set; }
        public string UniqueId { get; set; }
        public CreatorUserSrv Creator { get; set; }
        public bool? Active { get; set; }
        public ParentLoanContractSoftSrv ParentContract { get; set; }
        public List<SubLoanContractSoftSrv> SubContract { get; set; }
        public decimal? ContractSubscriptionFee { get; set; }
        public long? MinAcceptableRank { get; set; }

        public static LoanContractSrv Set(ResponseResultModels.LoanContractSrv contractSrv)
        {
            if (contractSrv == null)
                return null;

            return new LoanContractSrv()
            {
                Id = contractSrv.Id,
                Name = contractSrv.Name,
                Active = contractSrv.Active,
                AllBusinessesPermitted = contractSrv.AllBusinessesPermitted,
                AllProductsPermitted = contractSrv.AllProductsPermitted,
                AllTerminalPermitted = contractSrv.AllTerminalPermitted,
                AssuranceCreditUseRate = contractSrv.AssuranceCreditUseRate,
                AutoPayInstallment = contractSrv.AutoPayInstallment,
                BankDetailInfoSrv = LoanBankDetailInfoSrv.Set(contractSrv.BankDetailInfoSrv),
                CardContractInfoSrv = LoanCreditCardContractInfoSrv.Set(contractSrv.CardContractInfoSrv),
                CommissionAccountNumber = contractSrv.CommissionAccountNumber,
                CommissionPayTime = contractSrv.CommissionPayTime,
                CommissionRate = contractSrv.CommissionRate,
                ContractSubscriptionFee = contractSrv.ContractSubscriptionFee,
                CreationDate = contractSrv.CreationDate.ToSafeStringDateTimeWithoutDefault(),
                Creator = CreatorUserSrv.Set(contractSrv.Creator),
                DefaultPlan = DefaultPlanLoanPlanSrv.Set(contractSrv.DefaultPlan),
                EndDate = contractSrv.EndDate.ToSafeStringDateTimeWithoutDefault(),
                ExtendInfo = LoanContractExtendInfoSrv.Set(contractSrv.ExtendInfo),
                Grantor = LoanContractLoanGrantorSrv.Set(contractSrv.Grantor),
                GrantorSupplyAmount = contractSrv.GrantorSupplyAmount,
                GuaranteedRate = contractSrv.GuaranteedRate,
                Guarantor = contractSrv.Guarantor,
                InquiryNeededList = contractSrv.InquiryNeededList,
                InquiryPriorities = contractSrv.InquiryPriorities,
                LastVersion = contractSrv.LastVersion,
                LinkForSendInSms = contractSrv.LinkForSendInSms,
                LoanGrantorCeiling = contractSrv.LoanGrantorCeiling,
                MaxBreathingPeriodCount = contractSrv.MaxBreathingPeriodCount,
                MaxBreathingPeriodType = contractSrv.MaxBreathingPeriodType,
                MinAcceptableRank = contractSrv.MinAcceptableRank,
                OwnerUser = OwnerUserSrv.Set(contractSrv.OwnerUser),
                ParentContract = ParentLoanContractSoftSrv.Set(contractSrv.ParentContract),
                PartialInstallmentPayment = contractSrv.PartialInstallmentPayment,
                PermittedBusinessList = contractSrv.PermittedBusinessList?.Select(PermittedBusinessSoftSrv.Set)?.ToList(),
                PermittedContactTypeList = contractSrv.PermittedContactTypeList?.Select(ContactTypeSrv.Set)?.ToList(),
                PermittedProductList = contractSrv.PermittedProductList?.Select(ProductShortSrv.Set)?.ToList(),
                PermittedTerminalList = contractSrv.PermittedTerminalList?.Select(CmsTerminalSrv.Set)?.ToList(),
                PlanList = contractSrv.PlanList?.Select(PlanListLoanPlanSrv.Set).ToList(),
                PrepaidRate = contractSrv.PrepaidRate,
                RegisterInBank = contractSrv.RegisterInBank,
                RegisterInBankDuration = contractSrv.RegisterInBankDuration,
                RotativeCredit = contractSrv.RotativeCredit,
                SubContract = contractSrv.SubContract?.Select(SubLoanContractSoftSrv.Set)?.ToList(),
                SubscriptionFeeAccountNumber = contractSrv.SubscriptionFeeAccountNumber,
                SubscriptionVerificationNeeded = contractSrv.SubscriptionVerificationNeeded,
                UniqueId = contractSrv.UniqueId,
                VersionNumber = contractSrv.VersionNumber
            };
        }
    }
}
