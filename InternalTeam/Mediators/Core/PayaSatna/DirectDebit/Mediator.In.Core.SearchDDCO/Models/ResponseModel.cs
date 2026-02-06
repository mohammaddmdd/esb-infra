using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchDDCO.Models
{
    [XmlRoot(ElementName = "ir.dotin.directdebit.dto.model.DDCOSearchResult")]
    public class DDCOSearchResult
    {
        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }

        [XmlElement(ElementName = "debtorIban")]
        public string DebtorIban { get; set; }

        [XmlElement(ElementName = "endToEndId")]
        public string EndToEndId { get; set; }

        [XmlElement(ElementName = "foreignState")]
        public string State { get; set; }

        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement(ElementName = "creditorIban")]
        public string CreditorIban { get; set; }

        [XmlElement(ElementName = "dueDate")]
        public string DueDate { get; set; }

        [XmlElement(ElementName = "dueTime")]
        public string DueTime { get; set; }

        [XmlElement(ElementName = "fileUniqueIdentifier")]
        public string FileUniqueIdentifier { get; set; }

        [XmlElement(ElementName = "preNotificationDate")]
        public string PreNotificationDate { get; set; }

        [XmlElement(ElementName = "registerBranch")]
        public string RegisterBranch { get; set; }

        [XmlElement(ElementName = "creditorBranchCode")]
        public string CreditorBranchCode { get; set; }

        [XmlElement(ElementName = "creditorId")]
        public string CreditorId { get; set; }

        [XmlElement(ElementName = "creditorName")]
        public string CreditorName { get; set; }

        [XmlElement(ElementName = "debtorBranchCode")]
        public string DebtorBranchCode { get; set; }

        [XmlElement(ElementName = "debtorId")]
        public string DebtorId { get; set; }

        [XmlElement(ElementName = "debtorName")]
        public string DebtorName { get; set; }

        [XmlElement(ElementName = "preNotificationId")]
        public string PreNotificationId { get; set; }

        [XmlElement(ElementName = "referredDocNumber")]
        public string ReferredDocNumber { get; set; }

        [XmlElement(ElementName = "registerDate")]
        public string RegisterDate { get; set; }

        [XmlElement(ElementName = "requestCollectionDate")]
        public string RequestCollectionDate { get; set; }

        [XmlElement(ElementName = "transactionIdentification")]
        public string TransactionIdentification { get; set; }

        [XmlElement(ElementName = "transferMoneyBillNumber")]
        public string TransferMoneyBillNumber { get; set; }

        [XmlElement(ElementName = "creditorBank")]
        public string CreditorBank { get; set; }

        [XmlElement(ElementName = "debtorBank")]
        public string DebtorBank { get; set; }

        [XmlElement(ElementName = "foreignPurposeCode")]
        public string PurposeCode { get; set; }

        [XmlElement(ElementName = "messageId")]
        public string MessageId { get; set; }

        [XmlElement(ElementName = "currency")]
        public string Currency { get; set; }

        [XmlElement(ElementName = "additionalInformation")]
        public string AdditionalInformation { get; set; }

        [XmlElement(ElementName = "mandateRequestId")]
        public string MandateRequestId { get; set; }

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
        [XmlElement(ElementName = "persianPurposeCode")]
        public string PersianPurposeCode { get; set; }
        [XmlElement(ElementName = "persianState")]
        public string PersianState { get; set; }
    }

    [XmlRoot(ElementName = "ddcoSearchResult")]
    public class DdcoSearchResult
    {
        [XmlElement(ElementName = "ir.dotin.directdebit.dto.model.DDCOSearchResult")]
        public List<DDCOSearchResult> DDCOSearchResult { get; set; }
    }

    [XmlRoot(ElementName = "ir.dotin.directdebit.dto.model.DDCOSearchResultReturnVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "ddcoSearchResult")]
        public DdcoSearchResult DdcoSearchResult { get; set; }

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