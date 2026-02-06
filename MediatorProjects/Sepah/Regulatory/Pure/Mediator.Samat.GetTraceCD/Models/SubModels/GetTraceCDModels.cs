using System.Xml.Serialization;

namespace Mediator.Samat.GetTraceCD.Models.SubModels;


[XmlRoot(ElementName = "GetTraceCDResponse", Namespace = "http://tempuri.org/")]
public class GetTraceCDResponse
{
    [XmlElement(ElementName = "GetTraceCDResult")]
    public GetTraceCDResult GetTraceCDResult { get; set; }
}

[XmlRoot(ElementName = "GetTashilat_TraceCDResponse", Namespace = "http://tempuri.org/")]
public class GetTashilatTraceCDResponse
{
    [XmlElement(ElementName = "GetTashilat_TraceCDResult", Namespace = "http://tempuri.org/")]
    public GetTashilatTraceCDResult GetTashilatTraceCDResult { get; set; }
}
