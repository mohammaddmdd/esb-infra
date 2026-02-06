using System.Xml.Serialization;

namespace Mediator.Samat.GetTraceCD.Models.SubModels;


[XmlRoot(ElementName = "GetTraceCDResult")]
public class GetTraceCDResult
{
    [XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public Errors Errors { get; set; }
    [XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public bool? HasError { get; set; }
    [XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public string ReturnValue { get; set; }
}

[XmlRoot(ElementName = "GetTashilat_TraceCDResult", Namespace = "http://tempuri.org/")]
public class GetTashilatTraceCDResult 
{
    [XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public Errors Errors { get; set; }
    [XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public bool? HasError { get; set; }
    [XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public string ReturnValue { get; set; }
}
