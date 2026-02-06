using System.Xml.Serialization;
using System.Collections.Generic;
using Mediator.Ex.Samat.SendEtebarNew.Models.SubModels;

namespace Mediator.Ex.Samat.SendEtebarNew.Models
{
    [XmlRoot(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class Errors
    {
        [XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public List<ErrorResponse> Error { get; set; }
    }

    [XmlRoot(ElementName = "SendEtebarNewResult", Namespace = "http://tempuri.org/")]
    public class SendEtebarNewResult
    {
        [XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public Errors Errors { get; set; }

        [XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string HasError { get; set; }

        [XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string ReturnValue { get; set; }

    }

    [XmlRoot(ElementName = "SendEtebarNewResponse", Namespace = "http://tempuri.org/")]
    public class SendEtebarNewResponse
    {
        [XmlElement(ElementName = "SendEtebarNewResult", Namespace = "http://tempuri.org/")]
        public SendEtebarNewResult SendEtebarNewResult { get; set; }

    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "SendEtebarNewResponse", Namespace = "http://tempuri.org/")]
        public SendEtebarNewResponse SendEtebarNewResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Response
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }
}


