using System.Xml.Serialization;

namespace Mediator.Samat.GetTraceCD.Models.SubModels;

[XmlRoot(ElementName = "Body")]
public class BodyV2
{
    [XmlElement(ElementName = "GetTraceCDResponse", Namespace = "http://tempuri.org/")]
    public GetTraceCDResponse GetTraceCDResponse { get; set; }
}

[XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
public class BodyV3
{
    [XmlElement(ElementName = "GetTashilat_TraceCDResponse", Namespace = "http://tempuri.org/")]
    public GetTashilatTraceCDResponse GetTashilatTraceCDResponse { get; set; }
}
