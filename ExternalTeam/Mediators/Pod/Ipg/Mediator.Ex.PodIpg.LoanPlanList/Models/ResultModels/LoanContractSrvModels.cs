using System.Collections.Generic;
using System.Linq;
using Mediator.Ex.PodIpg.LoanPlanList.Extentions;
using Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models.ResultModels
{
    public class LoanContractSrvResult
    {
        public long? Id { get; set; }

        public string CreationDate { get; set; }

        public string Guarantor { get; set; }

        public List<LoanPlanSrvResult> PlanList { get; set; }

        public LoanGrantorSrvResult Grantor { get; set; }

        public decimal? CommissionRate { get; set; }

        public decimal? GuaranteedRate { get; set; }

        public decimal? AssuranceCreditUseRate { get; set; }

        public string VersionNumber { get; set; }

        public bool? LastVersion { get; set; }

        public bool? AllBusinessesPermitted { get; set; }

        public bool? AllProductsPermitted { get; set; }

        public bool? AllTerminalPermitted { get; set; }

        public List<BusinessSoftSrvResult> PermittedBusinessList { get; set; }

        public List<ProductShortSrvResult> PermittedProductList { get; set; }

        public List<ContactTypeSrvResult> PermittedContactTypeList { get; set; }

        public List<CmsTerminalSrvResult> PermittedTerminalList { get; set; }

        public decimal? LoanGrantorCeiling { get; set; }

        public string MaxBreathingPeriodType { get; set; }

        public long? MaxBreathingPeriodCount { get; set; }

        public LoanPlanSrvResult DefaultPlan { get; set; }

        public string EndDate { get; set; }

        public UserSrvResult OwnerUser { get; set; }

        public List<string> InquiryNeededList { get; set; }

        public List<long> InquiryPriorities { get; set; }

        public bool? AutoPayInstallment { get; set; }

        public bool? SubscriptionVerificationNeeded { get; set; }

        public bool? RotativeCredit { get; set; }

        public LoanCreditCardContractInfoSrvResult CardContractInfoSrv { get; set; }

        public decimal? PrepaidRate { get; set; }

        public bool? RegisterInBank { get; set; }

        public long? RegisterInBankDuration { get; set; }

        public LoanBankDetailInfoSrvResult BankDetailInfoSrv { get; set; }

        public bool? PartialInstallmentPayment { get; set; }

        public LoanContractExtendInfoSrvResult ExtendInfo { get; set; }

        public decimal? GrantorSupplyAmount { get; set; }

        public string LinkForSendInSms { get; set; }

        public string SubscriptionFeeAccountNumber { get; set; }

        public string CommissionAccountNumber { get; set; }

        public string CommissionPayTime { get; set; }

        public string Name { get; set; }

        public string UniqueId { get; set; }

        public UserSrvResult Creator { get; set; }

        public bool? Active { get; set; }

        public LoanContractSoftSrvResult ParentContract { get; set; }

        public List<LoanContractSoftSrvResult> SubContracts { get; set; }

        public decimal? ContractSubscriptionFee { get; set; }

        public long? MinAcceptableRank { get; set; }

        public static LoanContractSrvResult Set(LoanContractSrv response)
        {
            if (response == null)
                return null;

            return new LoanContractSrvResult
            {
                Id = response.Id,
                CreationDate = response.CreationDate.ToSafeStringDateTimeWithoutDefault(),
                Guarantor = response.Guarantor,
                PlanList = response.PlanList?.Select(LoanPlanSrvResult.Set).ToList(),
                Grantor = LoanGrantorSrvResult.Set(response.Grantor),
                CommissionRate = response.CommissionRate,
                GuaranteedRate = response.GuaranteedRate,
                AssuranceCreditUseRate = response.AssuranceCreditUseRate,
                VersionNumber = response.VersionNumber,
                LastVersion = response.LastVersion,
                AllBusinessesPermitted = response.AllBusinessesPermitted,
                AllProductsPermitted = response.AllProductsPermitted,
                AllTerminalPermitted = response.AllTerminalPermitted,
                PermittedBusinessList = response.PermittedBusinessList?.Select(BusinessSoftSrvResult.Set).ToList(),
                PermittedProductList = response.PermittedProductList?.Select(ProductShortSrvResult.Set).ToList(),
                PermittedContactTypeList = response.PermittedContactTypeList?.Select(ContactTypeSrvResult.Set).ToList(),
                PermittedTerminalList = response.PermittedTerminalList?.Select(CmsTerminalSrvResult.Set).ToList(),
                LoanGrantorCeiling = response.LoanGrantorCeiling,
                MaxBreathingPeriodType = response.MaxBreathingPeriodType,
                MaxBreathingPeriodCount = response.MaxBreathingPeriodCount,
                EndDate = response.EndDate.ToSafeStringDateTimeWithoutDefault(),
                OwnerUser = UserSrvResult.Set(response.OwnerUser),
                InquiryNeededList = response.InquiryNeededList,
                InquiryPriorities = response.InquiryPriorities,
                AutoPayInstallment = response.AutoPayInstallment,
                SubscriptionVerificationNeeded = response.SubscriptionVerificationNeeded,
                RotativeCredit = response.RotativeCredit,
                CardContractInfoSrv = LoanCreditCardContractInfoSrvResult.Set(response.CardContractInfoSrv),
                PrepaidRate = response.PrepaidRate,
                RegisterInBank = response.RegisterInBank,
                RegisterInBankDuration = response.RegisterInBankDuration,
                BankDetailInfoSrv = LoanBankDetailInfoSrvResult.Set(response.BankDetailInfoSrv),
                PartialInstallmentPayment = response.PartialInstallmentPayment,
                ExtendInfo = LoanContractExtendInfoSrvResult.Set(response.ExtendInfo),
                GrantorSupplyAmount = response.GrantorSupplyAmount,
                LinkForSendInSms = response.LinkForSendInSms,
                SubscriptionFeeAccountNumber = response.SubscriptionFeeAccountNumber,
                CommissionAccountNumber = response.CommissionAccountNumber,
                CommissionPayTime = response.CommissionPayTime,
                Name = response.Name,
                UniqueId = response.UniqueId,
                Creator = UserSrvResult.Set(response.Creator),
                Active = response.Active,
                ParentContract = LoanContractSoftSrvResult.Set(response.ParentContract),
                SubContracts = response.SubContracts?.Select(LoanContractSoftSrvResult.Set).ToList(),
                ContractSubscriptionFee = response.ContractSubscriptionFee,
                MinAcceptableRank = response.MinAcceptableRank,
                DefaultPlan = LoanPlanSrvResult.Set(response.DefaultPlan)
            };
        }
    }
}
