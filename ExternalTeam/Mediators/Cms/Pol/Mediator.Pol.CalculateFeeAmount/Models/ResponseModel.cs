using System.Xml.Serialization;

namespace Mediator.Pol.CalculateFeeAmount.Models
{
    [XmlRoot(ElementName = "com.fanap.pol.valueobjects.service.response.transaction.PolCalculateFeeAmountResponseVO")]
    public class Response
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }

        [XmlElement(ElementName = "message")]
        public string Message { get; set; }

        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }

        [XmlElement(ElementName = "feeAmount")]
        public double? FeeAmount { get; set; }
    }
}
