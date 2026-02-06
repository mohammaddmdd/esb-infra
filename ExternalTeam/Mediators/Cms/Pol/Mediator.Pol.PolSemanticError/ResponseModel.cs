using System.Xml.Serialization;

namespace Mediator.Pol.PolSemanticError
{
    [XmlRoot(ElementName = "com.fanap.pol.valueobjects.service.response.transaction.PolPacsResponseVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "transactionId")]
        public string TransactionId { get; set; }
    }
}
