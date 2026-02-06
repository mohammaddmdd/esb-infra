using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetCurrencies.Models
{
    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.GetCurrenciesResponseVO")]
    public class GetCurrenciesResponseVO
    {
        [XmlElement(ElementName = "isoCode")]
        public string IsoCode { get; set; }

        [XmlElement(ElementName = "swiftCode")]
        public string SwiftCode { get; set; }

        [XmlElement(ElementName = "centralBankCode")]
        public string CentralBankCode { get; set; }

        [XmlElement(ElementName = "foreignName")]
        public string ForeignName { get; set; }

        [XmlElement(ElementName = "currencyName")]
        public string CurrencyName { get; set; }

        [XmlElement(ElementName = "refrenceCurrencyName")]
        public string RefrenceCurrencyName { get; set; }

        [XmlElement(ElementName = "currencyTypeName")]
        public string CurrencyTypeName { get; set; }

        [XmlElement(ElementName = "globalCode")]
        public string GlobalCode { get; set; }

        [XmlElement(ElementName = "marketRate")]
        public string MarketRate { get; set; }

        [XmlElement(ElementName = "reference")]
        public string Reference { get; set; }
    }

    [XmlRoot(ElementName = "currencyVOList")]
    public class CurrencyVOList
    {
        [XmlElement(ElementName = "com.fanap.business.gl.valueobjects.GetCurrenciesResponseVO")]
        public List<GetCurrenciesResponseVO> GetCurrenciesResponseVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.CurrencyServiceVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "currencyVOList")]
        public CurrencyVOList CurrencyVOList { get; set; }
    }
}
