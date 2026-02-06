using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.In.Core.DepositIbanInquiryReceive.Models
{
    [XmlRoot(ElementName = "com.fanap.service.customer.serviceobjects.SharedCustomer")]
    public class SharedCustomer
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; } 
        [XmlElement(ElementName = "title")]
        public string Title { get; set; } 
        [XmlElement(ElementName = "real")]
        public string Real { get; set; }
        [XmlElement(ElementName = "relatedCustomers")]
        public string RelatedCustomers { get; set; }
        [XmlElement(ElementName = "firstName")]
        public string FirstName { get; set; }
        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }
        [XmlElement(ElementName = "liveStatus")]
        public bool LiveStatus { get; set; }
        [XmlElement(ElementName = "notRegistered")]
        public string NotRegistered { get; set; }
        [XmlElement(ElementName = "checkActivityStatus")]
        public string CheckActivityStatus { get; set; }
        [XmlElement(ElementName = "specialReal")]
        public string SpecialReal { get; set; }
        [XmlElement(ElementName = "isSpecial")]
        public string IsSpecial { get; set; }
        [XmlElement(ElementName = "uploadCustomer")]
        public string UploadCustomer { get; set; }
        [XmlElement(ElementName = "levelStatusId")]
        public string LevelStatusId { get; set; }
        [XmlElement(ElementName = "levelTypeId")]
        public string LevelTypeId { get; set; }
        [XmlElement(ElementName = "levelId")]
        public string LevelId { get; set; }
        [XmlElement(ElementName = "isInitializeSignatures")]
        public string IsInitializeSignatures { get; set; }
        [XmlElement(ElementName = "isEndSettleManager")]
        public string IsendSettleManager { get; set; }
    }

    [XmlRoot(ElementName = "sharedCustomers")]
    public class SharedCustomers
    {
        [XmlElement(ElementName = "com.fanap.service.customer.serviceobjects.SharedCustomer")]
        public List<SharedCustomer> SharedCustomer { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.ibanInquiry.Message03")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "accountType")]
        public string AccountType { get; set; }
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
        [XmlElement(ElementName = "accountStatus")]
        public string AccountStatus { get; set; }
        [XmlElement(ElementName = "paymentCode")]
        public string PaymentCode { get; set; }
        [XmlElement(ElementName = "paymentCodeValid")]
        public bool PaymentCodeValid { get; set; }
        [XmlElement(ElementName = "depositTitle")]
        public string DepositTitle { get; set; }
        [XmlElement(ElementName = "sharedCustomers")]
        public SharedCustomers SharedCustomers { get; set; }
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

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.newibaninquiry.Message04ServiceReturnVO")]
    public class Message04ServiceReturnVO
    {
        [XmlElement(ElementName = "paymentCode")]
        public string PaymentCode { get; set; }
        [XmlElement(ElementName = "paymentCodeValid")]
        public string PaymentCodeValid { get; set; }
        [XmlElement(ElementName = "accountStatus")]
        public string AccountStatus { get; set; }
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