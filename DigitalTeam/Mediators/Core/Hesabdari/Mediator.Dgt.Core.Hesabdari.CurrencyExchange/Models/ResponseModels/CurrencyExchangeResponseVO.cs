
using System.Xml.Serialization;

namespace Mediator.Dgt.Core.Hesabdari.CurrencyExchange.Models.ResponseModels
{
    [XmlRoot(ElementName = "currencyExchangeResponseVO")]
    public class CurrencyExchangeResponseVO
    {
        [XmlElement(ElementName = "fromAmount")]
        public string FromAmount { get; set; }

        [XmlElement(ElementName = "toAmount")]
        public string ToAmount { get; set; }

        [XmlElement(ElementName = "fromSwiftCode")]
        public string FromSwiftCode { get; set; }

        [XmlElement(ElementName = "toSwiftCode")]
        public string ToSwiftCode { get; set; }

        [XmlElement(ElementName = "fromExchangeRate")]
        public string FromExchangeRate { get; set; }

        [XmlElement(ElementName = "toExchangeRate")]
        public string ToExchangeRate { get; set; }


    }
}
