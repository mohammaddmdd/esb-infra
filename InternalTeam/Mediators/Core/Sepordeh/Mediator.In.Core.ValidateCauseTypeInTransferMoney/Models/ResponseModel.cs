using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.ValidateCauseTypeInTransferMoney.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.transfermoney.TransactionCauseTypeResultVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "causeType")]
        public string CauseType { get; set; }

        [XmlElement(ElementName = "sameCustomerItemInfo")]
        public SameCustomerItemInfo SameCustomerItemInfo { get; set; }

        [XmlElement(ElementName = "sourceSharedDepositNumberOrIban")]
        public SourceSharedDepositNumberOrIban SourceSharedDepositNumberOrIban { get; set; }

        [XmlElement(ElementName = "destSharedDepositNumberOrIban")]
        public DestSharedDepositNumberOrIban DestSharedDepositNumberOrIban { get; set; }
    }

    [XmlRoot(ElementName = "sameCustomerItemInfo")]
    public class SameCustomerItemInfo
    {
        [XmlElement(ElementName = "debtorItem")]
        public string DebtorItem { get; set; }

        [XmlElement(ElementName = "creditorItem")]
        public string CreditorItem { get; set; }

        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }
    }

    [XmlRoot(ElementName = "sourceSharedDepositNumberOrIban")]
    public class SourceSharedDepositNumberOrIban
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }

    [XmlRoot(ElementName = "destSharedDepositNumberOrIban")]
    public class DestSharedDepositNumberOrIban
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }
}
