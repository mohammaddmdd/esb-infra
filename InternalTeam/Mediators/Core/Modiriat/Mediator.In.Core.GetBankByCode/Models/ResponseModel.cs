using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetBankByCode.Models
{
    [XmlRoot(ElementName = "com.fanap.business.management.valueobjects.BankVO")]
    public class BankVO
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "foreignName")]
        public string ForeignName { get; set; }
        [XmlElement(ElementName = "globalCode")]
        public string GlobalCode { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "swiftCode")]
        public string SwiftCode { get; set; }
    }

    [XmlRoot(ElementName = "bankVOS")]
    public class BankVOS
    {
        [XmlElement(ElementName = "com.fanap.business.management.valueobjects.BankVO")]
        public List<BankVO> BankVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.management.valueobjects.BanksServiceResultVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "bankVOS")]
        public BankVOS BankVOS { get; set; }
    }
}