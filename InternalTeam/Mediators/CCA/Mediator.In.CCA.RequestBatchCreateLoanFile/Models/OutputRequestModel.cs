
using Mediator.In.CCA.RequestBatchCreateLoanFile.Helper;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.CCA.RequestBatchCreateLoanFile.Models
{
    public class OutputRequestModel
    {
        public string RequestTitle { get; set; }
        public string DepositorCustomerNumber { get; set; }
        public string LoanTypeCode { get; set; }
        public string UseType { get; set; }
        public bool IsAutomaticInstallmentPayment { get; set; }
        public bool? IsDoneAllInOneDay { get; set; }
        public string AssuranceTypeCode { get; set; }
        public int? AssuranceAddMethod { get; set; }
        public string AssuranceAmountPercent { get; set; }
        public string LifeInsuranceCompanyCode { get; set; }
        public string GrantLoanDepositNumber { get; set; }
        public string DocDescriptionTransfer { get; set; }
        public int? GroupLoanType { get; set; }
        public string ResourcesReturnNumber { get; set; }
        public string MainResourcesNumber { get; set; }
        public bool? IsDefinedGranterBranch { get; set; }
        public List<RequestDetailModel> RequestDetails { get; set; }
   
        public static byte[] Create(InputRequestModel inputRequestModel)
        {
            return new OutputRequestModel
            {
                AssuranceAmountPercent = string.IsNullOrEmpty(inputRequestModel.AssuranceAmountPercent)? null: inputRequestModel.AssuranceAmountPercent,
                AssuranceTypeCode = inputRequestModel.AssuranceTypeCode,
                AssuranceAddMethod = inputRequestModel.AssuranceAddMethod != null ? inputRequestModel.AssuranceAddMethod.ToSafeInt() : null,
                DocDescriptionTransfer = inputRequestModel.DocDescriptionTransfer,
                DepositorCustomerNumber = inputRequestModel.DepositorCustomerNumber,
                GrantLoanDepositNumber = inputRequestModel.GrantLoanDepositNumber,
                GroupLoanType = inputRequestModel.GroupLoanType.ToSafeInt(),
                IsAutomaticInstallmentPayment = inputRequestModel.IsAutomaticInstallmentPayment,
                IsDoneAllInOneDay = inputRequestModel.IsDoneAllInOneDay,
                LifeInsuranceCompanyCode = inputRequestModel.LifeInsuranceCompanyCode,
                LoanTypeCode = inputRequestModel.LoanTypeCode,
                RequestTitle = inputRequestModel.RequestTitle,
                UseType = inputRequestModel.UseType,
                ResourcesReturnNumber = inputRequestModel.ResourcesReturnNumber,
                MainResourcesNumber = inputRequestModel.MainResourcesNumber,
                IsDefinedGranterBranch = inputRequestModel.IsDefinedGranterBranch,
                RequestDetails = inputRequestModel.RequestDetails.Select(x => new RequestDetailModel
                {
                    AccountNumber = x.AccountNumber,
                    Amount = x.Amount,
                    ApprovalReference = x.ApprovalReference,
                    AssuranceSerial = x.AssuranceSerial,
                    AssuranceTypeCode = x.AssuranceTypeCode,
                    AssuranceTypeDescription = x.AssuranceTypeDescription,
                    AssuranceTypePercent = x.AssuranceTypePercent,
                    AssuranceUsedCost = x.AssuranceUsedCost,
                    AutomaticInstallmentPaymentDeposit = x.AutomaticInstallmentPaymentDeposit,
                    BonusRate = x.BonusRate,
                    BreakPeriod = x.BreakPeriod,
                    CustomerNumber = x.CustomerNumber,
                    DepositNumber = x.DepositNumber,
                    Description = x.Description,
                    Duration = x.Duration,
                    EconomicalSectionCode = x.EconomicalSectionCode,
                    EndDepositDate = x.EndDepositDate,
                    ExceptionCode = x.ExceptionCode,
                    GrantAmount = x.GrantAmount,
                    GrantConditionTitle = x.GrantConditionTitle,
                    GrantDepositNumber = x.GrantDepositNumber,
                    GrantEffectiveDate = x.GrantEffectiveDate,
                    GuaranteePercent = x.GuaranteePercent.GetGuarantee(),
                    Guarantor = x.Guarantor.GetGuarantee(),
                    InquiryNumber = x.InquiryNumber,
                    InstallmentCount = x.InstallmentCount,
                    InstallmentPeriod = x.InstallmentPeriod,
                    IsicEconomicalSection = x.IsicEconomicalSection,
                    IsicSubEconomicalSection = x.IsicSubEconomicalSection,
                    LifeInsuranceTaxDepositNumber = x.LifeInsuranceTaxDepositNumber,
                    LoanFileDayDuration = x.LoanFileDayDuration,
                    Location = x.Location,
                    MainResource = x.MainResource,
                    PaymentResource = x.PaymentResource,
                    PreferedRate = x.PreferedRate,
                    Rate = x.Rate,
                    ReasonTypeCode = x.ReasonTypeCode,
                    ResourceCode = x.ResourceCode,
                    RuleDepositNumber = x.RuleDepositNumber,
                    SanctionDuration = x.SanctionDuration,
                    SpecialSanctionNumber = x.SpecialSanctionNumber,
                    VojoohType = x.VojoohType,

                    CurrentBranch = x.CurrentBranch
                }).ToList()

            }.ToJson().ConvertToBytes();
        }

    }

    public class RequestDetailModel
    {
        public string CustomerNumber { get; set; }
        public string EconomicalSectionCode { get; set; }
        public string Amount { get; set; }
        public string Duration { get; set; }
        public string Description { get; set; }
        public string InstallmentCount { get; set; }
        public string InstallmentPeriod { get; set; }
        public string Guarantor { get; set; }
        public string GuaranteePercent { get; set; }
        public string SpecialSanctionNumber { get; set; }
        public string ApprovalReference { get; set; }
        public string SanctionDuration { get; set; }
        public string ReasonTypeCode { get; set; }
        public string ResourceCode { get; set; }
        public string GrantAmount { get; set; }
        public string InquiryNumber { get; set; }
        public string IsicEconomicalSection { get; set; }
        public string IsicSubEconomicalSection { get; set; }
        public string PreferedRate { get; set; }
        public string GrantDepositNumber { get; set; }
        public string LifeInsuranceTaxDepositNumber { get; set; }
        public string Location { get; set; }
        public string GrantConditionTitle { get; set; }
        public string BreakPeriod { get; set; }
        public string AutomaticInstallmentPaymentDeposit { get; set; }
        public string RuleDepositNumber { get; set; }
        public string Rate { get; set; }
        public string BonusRate { get; set; }
        public string LoanFileDayDuration { get; set; }
        public string ExceptionCode { get; set; }
        public string EndDepositDate { get; set; }
        public string VojoohType { get; set; }
        public string MainResource { get; set; }
        public string PaymentResource { get; set; }
        public string AccountNumber { get; set; }
        public string AssuranceSerial { get; set; }
        public string AssuranceTypeCode { get; set; }
        public string AssuranceTypeDescription { get; set; }
        public string AssuranceTypePercent { get; set; }
        public string AssuranceUsedCost { get; set; }
        public string DepositNumber { get; set; }
        public string GrantEffectiveDate { get; set; }
        public string CurrentBranch { get; set; }
    }
}
