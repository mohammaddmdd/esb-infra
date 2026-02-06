using System.Collections.Generic;
using System.Xml.Serialization;

namespace ServiceBus.ApiGateway.BTM.ResponseModels
{
    [XmlRoot(ElementName = "reverseDocumentNumbers")]
    public class ReverseDocumentNumbers
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.ReceiveCommissionServiceVO")]
    public class ReceiveCommissionServiceVO {
    [XmlElement(ElementName = "reverseDocumentNumbers")]
    public ReverseDocumentNumbers ReverseDocumentNumbers { get; set; }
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
}
