using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Mediator.Ex.Samat.GetEstelamVasighe.Models.SubModels;

namespace Mediator.Ex.Samat.GetEstelamVasighe.Models
{

    [XmlRoot(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class Errors
    {
        [XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public List<ErrorResponse> Error { get; set; }
    }

    [XmlRoot(ElementName = "EstelamVasigheRows", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class EstelamVasigheRows
    {
        [XmlElement(ElementName = "EstelamVasigheRow", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public List<EstelamVasigheRowResponse> EstelamVasigheRow { get; set; }
    }


    [XmlRoot(ElementName = "GetEstelamVasigheResult", Namespace = "http://tempuri.org/")]
    public class GetEstelamVasigheResult
    {
        [XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public Errors Errors { get; set; }
        [XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string HasError { get; set; }
        [XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public ReturnValueResponse ReturnValue { get; set; }

    }

    [XmlRoot(ElementName = "GetEstelamVasigheResponse", Namespace = "http://tempuri.org/")]
    public class GetEstelamVasigheResponse
    {
        [XmlElement(ElementName = "GetEstelamVasigheResult", Namespace = "http://tempuri.org/")]
        public GetEstelamVasigheResult GetEstelamVasigheResult { get; set; }

    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "GetEstelamVasigheResponse", Namespace = "http://tempuri.org/")]
        public GetEstelamVasigheResponse GetEstelamVasigheResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    [Serializable]
    public class Response
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }
}


