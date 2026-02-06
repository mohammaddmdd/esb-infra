using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;
namespace Mediator.In.Core.OpenIncapableDeposit.Models
{

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
    public class TransferMoneyReturnVO : GeneralVO
    {
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
        [XmlElement(ElementName = "depositIBAN")]
        public string DepositIBAN { get; set; }
        [XmlElement(ElementName = "currentAmount")]
        public string CurrentAmount { get; set; }
        [XmlElement(ElementName = "currentWithdrawableAmount")]
        public string CurrentWithdrawableAmount { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
        public TransferMoneyReturnVO TransferMoneyReturnVO { get; set; }
    }

}