using System.Xml.Serialization;

namespace Mediator.Pol.PolAuthorizeRequest.Models;

[XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.OTPGenerationResultVO")]
public class Response
{
    [XmlElement(ElementName = "rsCode")]
    public string RsCode { get; set; }

    [XmlElement(ElementName = "inputData")]
    public string InputData { get; set; }

    [XmlElement(ElementName = "message")]
    public string Message { get; set; }
    
    [XmlElement(ElementName = "coreRSCode")]
    public string CoreRsCode { get; set; }
    
    [XmlElement(ElementName = "mobileNumber")]
    public string MobileNumber { get; set; }
    
    [XmlElement(ElementName = "dataValidUntilTimestamp")]
    public string DataValidUntilTimestamp { get; set; }
}
