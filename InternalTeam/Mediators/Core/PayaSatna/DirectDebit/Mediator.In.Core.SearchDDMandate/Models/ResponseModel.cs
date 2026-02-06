using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Mediator.In.Core.SearchDDMandate.Models
{
    [XmlRoot(ElementName = "ir.dotin.directdebit.dto.model.mandatecollection.DDMandateSearchResult")]
    public class DDMandateSearchResult
    {
        [XmlElement(ElementName = "mandateRequestId")]
        public string MandateRequestId { get; set; }
        [XmlElement(ElementName = "customerType")]
        public string CustomerType { get; set; }       
        [XmlElement(ElementName = "registerBranchCode")]
        public string RegisterBranchCode { get; set; }
        [XmlElement(ElementName = "expireDate")]
        public string ExpireDate { get; set; }
        [XmlElement(ElementName = "registerDate")]
        public string RegisterDate { get; set; }
        [XmlElement(ElementName = "activeDate")]
        public string ActiveDate { get; set; }
        [XmlElement(ElementName = "creditorAddress")]
        public string CreditorAddress { get; set; }
        [XmlElement(ElementName = "creditorBranchCode")]
        public string CreditorBranchCode { get; set; }
        [XmlElement(ElementName = "creditorEmailAddress")]
        public string CreditorEmailAddress { get; set; }
        [XmlElement(ElementName = "creditorIban")]
        public string CreditorIban { get; set; }
        [XmlElement(ElementName = "creditorId")]
        public string CreditorId { get; set; }
        [XmlElement(ElementName = "creditorMobileNumber")]
        public string CreditorMobileNumber { get; set; }
        [XmlElement(ElementName = "creditorName")]
        public string CreditorName { get; set; }
        [XmlElement(ElementName = "creditorNationalCode")]
        public string CreditorNationalCode { get; set; }
        [XmlElement(ElementName = "creditorPostalCode")]
        public string CreditorPostalCode { get; set; }
        [XmlElement(ElementName = "creditorRegistrationNo")]
        public string CreditorRegistrationNo { get; set; }
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "remainingAmountDepositNumber")]
        public string RemainingAmountDepositNumber { get; set; }
        [XmlElement(ElementName = "debtorAddress")]
        public string DebtorAddress { get; set; }
        [XmlElement(ElementName = "debtorBranchCode")]
        public string DebtorBranchCode { get; set; }
        [XmlElement(ElementName = "debtorEmailAddress")]
        public string DebtorEmailAddress { get; set; }
        [XmlElement(ElementName = "debtorIban")]
        public string DebtorIban { get; set; }
        [XmlElement(ElementName = "debtorNationalCode")]
        public string DebtorNationalCode { get; set; }
        [XmlElement(ElementName = "debtorMobileNumber")]
        public string DebtorMobileNumber { get; set; }
        [XmlElement(ElementName = "debtorName")]
        public string DebtorName { get; set; }
        [XmlElement(ElementName = "debtorPostalCode")]
        public string DebtorPostalCode { get; set; }
        [XmlElement(ElementName = "debtorRegistrationNo")]
        public string DebtorRegistrationNo { get; set; }
        [XmlElement(ElementName = "maxAmount")]
        public string MaxAmount { get; set; }
        [XmlElement(ElementName = "referredDocDate")]
        public string ReferredDocDate { get; set; }
        [XmlElement(ElementName = "referredDocNo")]
        public string ReferredDocNo { get; set; }
        [XmlElement(ElementName = "creditorBankName")]
        public string CreditorBankName { get; set; }
        [XmlElement(ElementName = "debtorBankName")]
        public string DebtorBankName { get; set; }
        [XmlElement(ElementName = "debtorNationality")]
        public string DebtorNationality { get; set; }
        [XmlElement(ElementName = "creditorNationality")]
        public string CreditorNationality { get; set; }
        [XmlElement(ElementName = "Period")]
        public string Period { get; set; }
        [XmlElement(ElementName = "persianMandateType")]
        public string PersianMandateType { get; set; }
        [XmlElement(ElementName = "foreignMandateType")]
        public string MandateType { get; set; }
        [XmlElement(ElementName = "persianReferredDocType")]
        public string PersianReferredDocType { get; set; }
        [XmlElement(ElementName = "foreignReferredDocType")]
        public string ReferredDocType { get; set; }
        [XmlElement(ElementName = "persianState")]
        public string PersianState { get; set; }
        [XmlElement(ElementName = "foreignState")]
        public string State { get; set; }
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
        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }
    }

    [XmlRoot(ElementName = "ddcoMandateSearchResult")]
    public class DdcoMandateSearchResult
    {
        [XmlElement(ElementName = "ir.dotin.directdebit.dto.model.mandatecollection.DDMandateSearchResult")]
        public List<DDMandateSearchResult> DDMandateSearchResult { get; set; }
    }

    [XmlRoot(ElementName = "ir.dotin.directdebit.dto.model.DDMandateSearchResultReturnVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "ddcoMandateSearchResult")]
        public DdcoMandateSearchResult DdcoMandateSearchResult { get; set; }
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