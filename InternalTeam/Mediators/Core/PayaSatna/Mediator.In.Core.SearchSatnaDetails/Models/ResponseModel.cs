using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchSatnaDetails.Models
{
    [XmlRoot(ElementName = "com.fanap.business.satna.valueobjects.C2CReturnVO")]
    public class C2CReturnVO
    {
        [XmlElement(ElementName = "senderReturnDepositNumber")]
        public string SenderReturnDepositNumber { get; set; }
        [XmlElement(ElementName = "sendDate")]
        public string SendDate { get; set; }
        [XmlElement(ElementName = "sendTime")]
        public string SendTime { get; set; }
        [XmlElement(ElementName = "senderCustomerNumber")]
        public string SenderCustomerNumber { get; set; }
        [XmlElement(ElementName = "senderName")]
        public string SenderName { get; set; }
        [XmlElement(ElementName = "senderLastName")]
        public string SenderLastName { get; set; }
        [XmlElement(ElementName = "cost")]
        public string Cost { get; set; }
        [XmlElement(ElementName = "recieverName")]
        public string RecieverName { get; set; }
        [XmlElement(ElementName = "recieverLastName")]
        public string RecieverLastName { get; set; }
        [XmlElement(ElementName = "destBankName")]
        public string DestBankName { get; set; }
        [XmlElement(ElementName = "destBranchName")]
        public string DestBranchName { get; set; }
        [XmlElement(ElementName = "recieverDepositNumber")]
        public string RecieverDepositNumber { get; set; }
        [XmlElement(ElementName = "userReferenceNumber")]
        public string UserReferenceNumber { get; set; }
        [XmlElement(ElementName = "referenceNumber")]
        public string ReferenceNumber { get; set; }
        [XmlElement(ElementName = "creationTime")]
        public string CreationTime { get; set; }
        [XmlElement(ElementName = "creationDate")]
        public string CreationDate { get; set; }
        [XmlElement(ElementName = "userName")]
        public string UserName { get; set; }
        [XmlElement(ElementName = "statusCode")]
        public string StatusCode { get; set; }
        [XmlElement(ElementName = "statusValue")]
        public string StatusValue { get; set; }
        [XmlElement(ElementName = "transactionChannelType")]
        public string TransactionChannelType { get; set; }
        [XmlElement(ElementName = "transactionNumber")]
        public string TransactionNumber { get; set; }
        [XmlElement(ElementName = "documentNumber")]
        public string DocumentNumber { get; set; }
        [XmlElement(ElementName = "senderDepositNumber")]
        public string SenderDepositNumber { get; set; }
        [XmlElement(ElementName = "dueDate")]
        public string DueDate { get; set; }
        [XmlElement(ElementName = "senderIban")]
        public string SenderIban { get; set; }
        [XmlElement(ElementName = "transactionId")]
        public string TransactionId { get; set; }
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
        [XmlElement(ElementName = "destBankCode")]
        public string DestBankCode { get; set; }
        [XmlElement(ElementName = "destBankSwiftCode")]
        public string DestBankSwiftCode { get; set; }
    }

    [XmlRoot(ElementName = "c2CReturnVOList")]
    public class C2CReturnVOList
    {
        [XmlElement(ElementName = "com.fanap.business.satna.valueobjects.C2CReturnVO")]
        public List<C2CReturnVO> C2CReturnVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.satna.valueobjects.C2CReturnVOs")]
    public class C2CReturnVOs
    {
        [XmlElement(ElementName = "c2CReturnVOList")]
        public C2CReturnVOList C2CReturnVOList { get; set; }
        [XmlElement(ElementName = "count")]
        public int Count { get; set; }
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
