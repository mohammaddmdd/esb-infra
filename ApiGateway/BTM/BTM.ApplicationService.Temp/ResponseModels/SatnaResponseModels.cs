using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ServiceBus.ApiGateway.BTM.ResponseModels
{
    [XmlRoot(ElementName = "com.fanap.business.satna.valueobjects.C2CReturnVO")]
    public class SatnaApproveNotifModel
    {
        [XmlElement(ElementName = "senderReturnDepositNumber")]
        public string SenderReturnDepositNumber { get; set; }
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
        [XmlElement(ElementName = "creationTime")]
        public string CreationTime { get; set; }
        [XmlElement(ElementName = "userName")]
        public string UserName { get; set; }
        [XmlElement(ElementName = "transactionChannelType")]
        public string TransactionChannelType { get; set; }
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


    [XmlType("com.fanap.business.satna.valueobjects.C2CReturnVO")]
    public class SatnaGeneralVo
    {
        public string rsCode { get; set; }
        public string transactionCode { get; set; }
        public otherValues otherValues { get; set; }
        public string errorMessage { get; set; }
        public string responseTimeMillis { get; set; }
        public string requestDateTime { get; set; }
        public string responseDateTime { get; set; }
    }
}
