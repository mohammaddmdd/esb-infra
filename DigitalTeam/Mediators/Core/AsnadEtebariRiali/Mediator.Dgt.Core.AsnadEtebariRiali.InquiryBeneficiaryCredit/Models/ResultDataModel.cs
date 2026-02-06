using Mediator.Dgt.Core.AsnadEtebariRiali.InquiryBeneficiaryCredit.Models.ResponseModels;
using Mediator.Dgt.Core.AsnadEtebariRiali.InquiryBeneficiaryCredit.Models.ResultModels;

namespace Mediator.Dgt.Core.AsnadEtebariRiali.InquiryBeneficiaryCredit.Models
{
    public class ResultData
    {
        public ResultDocumentReceipt DocumentReceipt { get; set; }

        public string CentralBankCode { get; set; }

        public string CustomerNumber { get; set; }

        public string CreditTypeTitle { get; set; }

        public string CreditTypeCode { get; set; }

        public string StartDate { get; set; }

        public string ExpiryDate { get; set; }

        public string Currency { get; set; }

        public decimal? PrepaymentRate { get; set; }

        public decimal? PrepaymentAmount { get; set; }

        public decimal? InterPayment { get; set; }

        public decimal? LcTotalWorth { get; set; }

        public string PerformaNumber { get; set; }

        public string PerformaExpiryDate { get; set; }

        public string ApplicantAdvisorName { get; set; }

        public string AdvisingAdvisorName { get; set; }

        public string ReceiveBranchName { get; set; }

        public string BeneficiaryNationalCode { get; set; }

        public string BeneficiaryFirstName { get; set; }

        public string BeneficiaryFamilyName { get; set; }

        public static ResultData Create(ResponseActiveCustomerCredit data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                DocumentReceipt = ResultDocumentReceipt.Create(data.IlcCreditDocumentReceiptVOS),
                CreditTypeTitle = data.CreditTypeTitle,
                CreditTypeCode = data.CreditTypeCode,
                CentralBankCode = data.CentralBankCode,
                CustomerNumber = data.CustomerNumber,
                StartDate = data.StartDate,
                ExpiryDate = data.ExpiryDate,
                Currency = data.Currency,
                PrepaymentRate = data.PrepaymentRate,
                PrepaymentAmount = data.PrepaymentAmount,
                InterPayment = data.InterPayment,
                LcTotalWorth = data.LcTotalWorth,
                PerformaNumber = data.PerformaNumber,
                PerformaExpiryDate = data.PerformaExpiryDate,
                ApplicantAdvisorName = data.ApplicantAdvisorName,
                AdvisingAdvisorName = data.AdvisingAdvisorName,
                ReceiveBranchName = data.ReceiveBranchName,
                BeneficiaryFirstName = data.BeneficiaryFirstName,
                BeneficiaryFamilyName = data.BeneficiaryFamilyName,
                BeneficiaryNationalCode = data.BeneficiaryNationalCode
            };
        }
    }
}