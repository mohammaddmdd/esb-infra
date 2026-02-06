using Mediator.In.CCA.CorrectRequestBatchLoanFile.Helper;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.CCA.CorrectRequestBatchLoanFile.Models
{
    public class OutputRequestModel
    {

        public string RequestNumber { get; set; }
        public List<RequestDetailModel> RequestDetails { get; set; }

        public static byte[] CreateRequest(InputRequestModel request)
        {

            return new OutputRequestModel
            {
                RequestNumber = request.RequestNumber,
                RequestDetails = request.RequestDetails.Select(x => new RequestDetailModel
                {
                    CustomerNumber = x.CustomerNumber,
                    EconomicalSectionCode = x.EconomicalSectionCode,
                    Amount = x.Amount,
                    Duration = x.Duration,
                    Description = x.Description,
                    InstallmentCount = x.InstallmentCount,
                    InstallmentPeriod = x.InstallmentPeriod,
                    Guarantor = x.Guarantor.GetGuarante(),
                    GuaranteePercent = x.GuaranteePercent.GetGuarante(),
                    SpecialSanctionNumber = x.SpecialSanctionNumber,
                    ApprovalReference = x.ApprovalReference,
                    SanctionDuration = x.SanctionDuration,
                    ReasonTypeCode = x.ReasonTypeCode,
                    ResourceCode = x.ResourceCode,
                    GrantAmount = x.GrantAmount,
                    InquiryNumber = x.InquiryNumber,
                    IsicEconomicalSection = x.IsicEconomicalSection,
                    IsicSubEconomicalSection = x.IsicSubEconomicalSection,
                    PreferedRate = x.PreferedRate,
                    GrantDepositNumber = x.GrantDepositNumber,
                    LifeInsuranceTaxDepositNumber = x.LifeInsuranceTaxDepositNumber,
                    Location = x.Location,
                    GrantConditionTitle = x.GrantConditionTitle,
                    BreakPeriod = x.BreakPeriod,
                    AutomaticInstallmentPaymentDeposit = x.AutomaticInstallmentPaymentDeposit,
                    RuleDepositNumber = x.RuleDepositNumber,
                    Rate = x.Rate,
                    BonusRate = x.BonusRate,
                    LoanFileDayDuration = x.LoanFileDayDuration,
                    ExceptionCode = x.ExceptionCode,
                    EndDepositDate = x.EndDepositDate,
                    VojoohType = x.VojoohType,
                    MainResource = x.MainResource,
                    PaymentResource = x.PaymentResource,
                    AssuranceSerial = x.AssuranceSerial,
                    AssuranceTypeCode = x.AssuranceTypeCode,
                    AssuranceTypeDescription = x.AssuranceTypeDescription,
                    AssuranceTypePercent = x.AssuranceTypePercent,
                    AssuranceUsedCost = x.AssuranceUsedCost,
                    CurrentBranch = x.CurrentBranch,
                }).ToList()
            }.ToSafeJson().ConvertToBytes();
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
        public string AssuranceSerial { get; set; }
        public string AssuranceTypeCode { get; set; }
        public string AssuranceTypeDescription { get; set; }
        public string AssuranceTypePercent { get; set; }
        public string AssuranceUsedCost { get; set; }
        public string CurrentBranch { get; set; }
    }
}