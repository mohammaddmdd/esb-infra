using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.LoadDepositByNumberOrIban.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.sima.CurrencyDTO")]
    public class CurrencyDTOItems
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "isoCode")]
        public string IsoCode { get; set; }
        [XmlElement(ElementName = "swiftCode")]
        public string SwiftCode { get; set; }
        [XmlElement(ElementName = "state")]
        public string State { get; set; }
    }

    [XmlRoot(ElementName = "currencyDTO")]
    public class CurrencyDTO
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.sima.CurrencyDTO")]
        public List<CurrencyDTOItems> CurrencyDTOItems { get; set; }
    }


    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.sima.DepositDTO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
        [XmlElement(ElementName = "iban")]
        public string Iban { get; set; }
        [XmlElement(ElementName = "currencyDTO")]
        public CurrencyDTO CurrencyDTO { get; set; }
    }
}