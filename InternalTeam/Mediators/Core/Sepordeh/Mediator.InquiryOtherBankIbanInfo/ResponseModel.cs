using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.InquiryOtherBankIbanInfo
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.ibanInquiry.AccountOwnerVO")]
    public class AccountOwnerVO
    {
        [XmlElement(ElementName = "firstName")]
        public string FirstName { get; set; }
        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }
    }

    [XmlRoot(ElementName = "accountOwner")]
    public class AccountOwner
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.ibanInquiry.AccountOwnerVO")]
        public List<AccountOwnerVO> AccountOwnerVo { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.ibanInquiry.Message04ServiceReturnVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "paymentCode")]
        public string PaymentCode { get; set; }
        [XmlElement(ElementName = "paymentCodeValid")]
        public string PaymentCodeValid { get; set; }
        [XmlElement(ElementName = "referenceNumber")]
        public string ReferenceNumber { get; set; }
        [XmlElement(ElementName = "requestedIban")]
        public string RequestedIban { get; set; }
        [XmlElement(ElementName = "accountNumber")]
        public string AccountNumber { get; set; }
        [XmlElement(ElementName = "accountStatus")]
        public string AccountStatus { get; set; }
        [XmlElement(ElementName = "paymentID")]
        public string PaymentID { get; set; }
        [XmlElement(ElementName = "paymentIDValid")]
        public string PaymentIDValid { get; set; }
        [XmlElement(ElementName = "accountComment")]
        public string AccountComment { get; set; }
        [XmlElement(ElementName = "errorCode")]
        public string ErrorCode { get; set; }
        [XmlElement(ElementName = "accountOwner")]
        public AccountOwner AccountOwner { get; set; }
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
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }
}
