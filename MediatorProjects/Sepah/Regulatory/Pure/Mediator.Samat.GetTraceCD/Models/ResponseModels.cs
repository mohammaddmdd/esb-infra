using Mediator.Samat.GetTraceCD.Models.SubModels;
using System.Xml.Serialization;

namespace Mediator.Samat.GetTraceCD.Models;

public interface IResponse { }

[XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
public class ResponseV2: IResponse
{
    [XmlElement(ElementName = "Body")]
    public BodyV2 Body { get; set; }
}

[XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
public class ResponseV3: IResponse
{
    [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public BodyV3 Body { get; set; }
}
