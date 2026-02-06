using System.Xml.Serialization;
using System.Collections.Generic;
using Mediator.Ex.Samat.GetEstelamAsli.Models.SubModels;

namespace Mediator.Ex.Samat.GetEstelamAsli.Models
{
    [XmlRoot(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class Errors
    {
        [XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public List<ErrorResponse> Error { get; set; }
    }

    [XmlRoot(ElementName = "EstelamAsliRows", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class EstelamAsliRows
    {
        [XmlElement(ElementName = "EstelamAsliRow", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public List<EstelamAsliRowResponse> EstelamAsliRow { get; set; }
    }

    [XmlRoot(ElementName = "GetEstelamAsliResult", Namespace = "http://tempuri.org/")]
    public class GetEstelamAsliResultResponse
    {
        [XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public Errors Errors { get; set; }

        [XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string HasError { get; set; }

        [XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public ReturnValueResponse ReturnValue { get; set; }
    }

    [XmlRoot(ElementName = "GetEstelamAsliResponse", Namespace = "http://tempuri.org/")]
    public class GetEstelamAsliResponse
    {
        [XmlElement(ElementName = "GetEstelamAsliResult", Namespace = "http://tempuri.org/")]
        public GetEstelamAsliResultResponse GetEstelamAsliResult { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "GetEstelamAsliResponse", Namespace = "http://tempuri.org/")]
        public GetEstelamAsliResponse GetEstelamAsliResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Response
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }
}
