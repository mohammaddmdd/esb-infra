using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.CCA.FailedGrantLoan.Models
{
    public class ResultDataModel
    {
        public List<RequestDetailResultDataModel> Result { get; set; }

        public List<string> ErrorMessages { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response != null && response.Data != null && response.Data?.RequestDetails != null && response.Data.RequestDetails.Any())
                return new ResultDataModel
                {
                    Result = response.Data.RequestDetails.Select(x => new RequestDetailResultDataModel
                    {
                        CustomerNumber = x.CustomerNumber,
                        EconomicalSectionCode = x.EconomicalSectionCode,
                        Duration = x.Duration,
                        Amount = x.Amount,
                        Description = x.Description,
                        Guarantor = x.Guarantor,
                        GuaranteePercent = x.GuaranteePercent,
                        InstallmentCount = x.InstallmentCount,
                        InstallmentPeriod = x.InstallmentPeriod,
                        SpecialSanctionNumber = x.SpecialSanctionNumber,
                        ApprovalReference = x.ApprovalReference,
                        SanctionDuration = x.SanctionDuration,
                        ReasonTypeCode = x.ReasonTypeCode,
                        ResourceCode = x.ResourceCode,
                        InquiryNumber = x.InquiryNumber,
                        IsicEconomicalSection = x.IsicEconomicalSection,
                        GrantConditionTitle = x.GrantConditionTitle,
                        BreakPeriod = x.BreakPeriod,
                        GrantDepositNumber = x.GrantDepositNumber,
                        ExceptionCode = x.ExceptionCode,
                        LifeInsuranceTaxDepositNumber = x.LifeInsuranceTaxDepositNumber,
                        ErrorMessage = x.ErrorMessage,
                        IsicSubEconomicalSection = x.IsicSubEconomicalSection,
                        PreferedRate = x.PreferedRate,
                        AutomaticInstallmentPaymentDeposit = x.AutomaticInstallmentPaymentDeposit,
                        RuleDepositNumber = x.RuleDepositNumber,
                        Rate = x.Rate,
                        BonusRate = x.BonusRate,
                        LoanFileDayDuration = x.LoanFileDayDuration,
                        EndDepositDate = x.EndDepositDate,
                        Location = x.Location,
                        MainResource = x.MainResource,
                        PaymentResource = x.PaymentResource,
                        VojoohType = x.VojoohType,
                        AssuranceSerial = x.AssuranceSerial,
                        AssuranceTypeCode = x.AssuranceTypeCode,
                        AssuranceTypeDescription = x.AssuranceTypeDescription,
                        AssuranceTypePercent = x.AssuranceTypePercent,
                        AssuranceUsedCost = x.AssuranceUsedCost,
                        CurrentBranch = x.CurrentBranch,
                    }).ToList(),
                };
            
            if (response != null && response.Errors != null && response.Errors.Any())
            {
                return new ResultDataModel
                {
                    ErrorMessages = response.Errors
                };
            }

            else return null;
        }





        public partial class RequestDetailResultDataModel
        {
            public string CustomerNumber { get; set; }
            public string EconomicalSectionCode { get; set; }
            public string Duration { get; set; }
            public string Amount { get; set; }
            public string Description { get; set; }
            public string Guarantor { get; set; }
            public string GuaranteePercent { get; set; }
            public string InstallmentCount { get; set; }
            public string InstallmentPeriod { get; set; }
            public string SpecialSanctionNumber { get; set; }
            public string ApprovalReference { get; set; }
            public string SanctionDuration { get; set; }
            public string ReasonTypeCode { get; set; }
            public string ResourceCode { get; set; }
            public string InquiryNumber { get; set; }
            public string IsicEconomicalSection { get; set; }
            public string GrantConditionTitle { get; set; }
            public string BreakPeriod { get; set; }
            public string GrantDepositNumber { get; set; }
            public string ExceptionCode { get; set; }
            public string LifeInsuranceTaxDepositNumber { get; set; }
            public string ErrorMessage { get; set; }
            public string IsicSubEconomicalSection { get; set; }
            public string PreferedRate { get; set; }
            public string AutomaticInstallmentPaymentDeposit { get; set; }
            public string RuleDepositNumber { get; set; }
            public string Rate { get; set; }
            public string BonusRate { get; set; }
            public string LoanFileDayDuration { get; set; }
            public string EndDepositDate { get; set; }
            public string Location { get; set; }
            public string MainResource { get; set; }
            public string PaymentResource { get; set; }
            public string VojoohType { get; set; }
            public string AssuranceSerial { get; set; }
            public string AssuranceTypeCode { get; set; }
            public string AssuranceTypeDescription { get; set; }
            public string AssuranceTypePercent { get; set; }
            public string AssuranceUsedCost { get; set; }
            public string CurrentBranch { get; set; }
        }
    }
}