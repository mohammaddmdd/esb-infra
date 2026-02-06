using Mediator.Dgt.Core.AsnadEtebariRiali.InquiryCustomerCredit.Models.ResponseModels;
using Mediator.Dgt.Core.AsnadEtebariRiali.InquiryCustomerCredit.Models.ResultModels;

namespace Mediator.Dgt.Core.AsnadEtebariRiali.InquiryCustomerCredit.Models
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
                AdvisingAdvisorName = data.AdvisingAdvisorName,
                ApplicantAdvisorName = data.ApplicantAdvisorName,
                BeneficiaryFamilyName = data.BeneficiaryFamilyName,
                BeneficiaryFirstName = data.BeneficiaryFirstName,
                BeneficiaryNationalCode = data.BeneficiaryNationalCode,
                CentralBankCode = data.CentralBankCode,
                CreditTypeCode = data.CreditTypeCode,
                CreditTypeTitle = data.CreditTypeTitle,
                Currency = data.Currency,
                CustomerNumber = data.CustomerNumber,
                ExpiryDate = data.ExpiryDate,
                InterPayment = data.InterPayment,
                LcTotalWorth = data.LcTotalWorth,
                PerformaExpiryDate = data.PerformaExpiryDate,
                PerformaNumber = data.PerformaNumber,
                PrepaymentAmount = data.PrepaymentAmount,
                PrepaymentRate = data.PrepaymentRate,
                ReceiveBranchName = data.ReceiveBranchName,
                StartDate = data.StartDate,
                DocumentReceipt = ResultDocumentReceipt.Create(data.IlcCreditDocumentReceiptVOS)
            };
        }
    }
}