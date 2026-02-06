using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Cms.BlockPin2Card
{
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.ResponseVO")]
    public class ResponseVo {
    [XmlElement(ElementName = "rsCode")]
    public string RsCode { get; set; }
    [XmlElement(ElementName = "message")]
    public string Message { get; set; }
    [XmlElement(ElementName = "inputData")]
    public string InputData { get; set; }
    [XmlElement(ElementName = "coreRSCode")]
    public string CoreRsCode { get; set; }
    }
}
