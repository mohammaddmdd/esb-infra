using System.Xml.Serialization;

namespace Mediator.In.Core.RegisterDDCO.Models
{
    [XmlRoot(ElementName = "com.fanap.business.report.valueobjects.directdebit.RegisterDDCOServiceVO")]
    public class RegisterDDCOServiceVO
    {
        [XmlElement(ElementName = "endToEndId")]
        public string EndToEndId { get; set; }

        [XmlElement(ElementName = "creditorName")]
        public string CreditorName { get; set; }

        [XmlElement(ElementName = "creditorBank")]
        public string CreditorBank { get; set; }

        [XmlElement(ElementName = "creditorId")]
        public string CreditorId { get; set; }

        [XmlElement(ElementName = "creditorIban")]
        public string CreditorIban { get; set; }

        [XmlElement(ElementName = "creditorBranchId")]
        public string CreditorBranchId { get; set; }

        [XmlElement(ElementName = "debtorBank")]
        public string DebtorBank { get; set; }

        [XmlElement(ElementName = "debtorName")]
        public string DebtorName { get; set; }

        [XmlElement(ElementName = "debtorId")]
        public string DebtorId { get; set; }

        [XmlElement(ElementName = "debtorIban")]
        public string DebtorIban { get; set; }

        [XmlElement(ElementName = "debtorBranchId")]
        public string DebtorBranchId { get; set; }

        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }

        [XmlElement(ElementName = "requestCollectionDate")]
        public string RequestCollectionDate { get; set; }

        [XmlElement(ElementName = "transferMoneyBillNumber")]
        public string TransferMoneyBillNumber { get; set; }

        [XmlElement(ElementName = "Currency")]
        public string Currency { get; set; }

        [XmlElement(ElementName = "preNotificationDate")]
        public string PreNotificationDate { get; set; }

        [XmlElement(ElementName = "preNotificationId")]
        public string PreNotificationId { get; set; }

        [XmlElement(ElementName = "purposeCode")]
        public string PurposeCode { get; set; }

        [XmlElement(ElementName = "referredDocNumber")]
        public string ReferredDocNumber { get; set; }

        [XmlElement(ElementName = "additionalInformation")]
        public string AdditionalInformation { get; set; }

        [XmlElement(ElementName = "state")]
        public string State { get; set; }

        [XmlElement(ElementName = "mandateRequestId")]
        public string MandateRequestId { get; set; }

        [XmlElement(ElementName = "maxAmount")]
        public string MaxAmount { get; set; }

        [XmlElement(ElementName = "fromDate")]
        public string FromDate { get; set; }

        [XmlElement(ElementName = "toDate")]
        public string ToDate { get; set; }

        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }

        [XmlElement(ElementName = "otherValues")]
        public string OtherValues { get; set; }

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
