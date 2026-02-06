using ServiceBus.ApiGateway.Core.Business.CoreModels;
using System.Xml.Serialization;

namespace Mediator.Dgt.Core.AsnadEtebariRiali.InquiryBeneficiaryCredit.Models.ResponseModels
{
    [XmlRoot(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.IlcActiveCustomerCreditVO")]
    public class ResponseActiveCustomerCredit
    {
        [XmlElement(ElementName = "ilcCreditDocumentReceiptVOS")]
        public ResponseDocumentReceipt IlcCreditDocumentReceiptVOS { get; set; }

        [XmlElement(ElementName = "centralBankCode")]
        public string CentralBankCode { get; set; }

        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement(ElementName = "creditTypeTitle")]
        public string CreditTypeTitle { get; set; }

        [XmlElement(ElementName = "creditTypeCode")]
        public string CreditTypeCode { get; set; }

        [XmlElement(ElementName = "startDate")]
        public string StartDate { get; set; }

        [XmlElement(ElementName = "expiryDate")]
        public string ExpiryDate { get; set; }

        [XmlElement(ElementName = "currency")]
        public string Currency { get; set; }

        [XmlElement(ElementName = "prepaymentRate")]
        public decimal? PrepaymentRate { get; set; }

        [XmlElement(ElementName = "prepaymentAmount")]
        public decimal? PrepaymentAmount { get; set; }

        [XmlElement(ElementName = "interPayment")]
        public decimal? InterPayment { get; set; }

        [XmlElement(ElementName = "lcTotalWorth")]
        public decimal? LcTotalWorth { get; set; }

        [XmlElement(ElementName = "performaNumber")]
        public string PerformaNumber { get; set; }

        [XmlElement(ElementName = "performaExpiryDate")]
        public string PerformaExpiryDate { get; set; }

        [XmlElement(ElementName = "applicantAdvisorName")]
        public string ApplicantAdvisorName { get; set; }

        [XmlElement(ElementName = "advisingAdvisorName")]
        public string AdvisingAdvisorName { get; set; }

        [XmlElement(ElementName = "receiveBranchName")]
        public string ReceiveBranchName { get; set; }

        [XmlElement(ElementName = "beneficiaryNationalCode")]
        public string BeneficiaryNationalCode { get; set; }

        [XmlElement(ElementName = "beneficiaryFirstName")]
        public string BeneficiaryFirstName { get; set; }

        [XmlElement(ElementName = "beneficiaryFamilyName")]
        public string BeneficiaryFamilyName { get; set; }

        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }

        [XmlElement(ElementName = "otherValues")]
        public otherValues OtherValues { get; set; }

        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }

        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }

        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }

        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }
}
