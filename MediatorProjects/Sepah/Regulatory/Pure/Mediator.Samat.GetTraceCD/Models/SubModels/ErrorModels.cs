using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Samat.GetTraceCD.Models.SubModels;


[XmlRoot(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
public class Errors
{
    [XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public List<Error> Error { get; set; }
}

[XmlRoot(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
public class Error
{
    [XmlElement(ElementName = "ErrorCd", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public string ErrorCd { get; set; }
    [XmlElement(ElementName = "ErrorDsc", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public string ErrorDsc { get; set; }
}
