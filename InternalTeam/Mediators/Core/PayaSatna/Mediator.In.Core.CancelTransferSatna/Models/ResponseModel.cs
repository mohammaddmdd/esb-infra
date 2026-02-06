using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.CancelTransferSatna.Models
{
    [XmlRoot(ElementName = "com.fanap.business.satna.valueobjects.C2CReturnVO")]
    public class ResponseModel : GeneralVO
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
        [XmlElement(ElementName = "creationDate")]
        public string CreationDate { get; set; }
        [XmlElement(ElementName = "transactionChannelType")]
        public string TransactionChannelType { get; set; }
        [XmlElement(ElementName = "destBankName")]
        public string DestBankName { get; set; }
    }
}