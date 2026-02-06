using Mediator.IPG.GetStatement.Models.SubModels;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.IPG.GetStatement.Models
{
    [XmlRoot(ElementName = "ObjArray", Namespace = "http://gateway.fanap.co.ir/")]
    public class ObjArray
    {
        [XmlElement(ElementName = "anyType", Namespace = "http://gateway.fanap.co.ir/")]
        public List<AnyType> AnyType { get; set; }
    }

    [XmlRoot(ElementName = "GetStatementResult", Namespace = "http://gateway.fanap.co.ir/")]
    public class GetStatementResult
    {
        [XmlElement(ElementName = "IsSuccess", Namespace = "http://gateway.fanap.co.ir/")]
        public bool IsSuccess { get; set; }
        [XmlElement(ElementName = "ObjArray", Namespace = "http://gateway.fanap.co.ir/")]
        public ObjArray ObjArray { get; set; }
        [XmlElement(ElementName = "Message", Namespace = "http://gateway.fanap.co.ir/")]
        public string Message { get; set; }
        [XmlElement(ElementName = "SeqNumber", Namespace = "http://gateway.fanap.co.ir/")]
        public string SeqNumber { get; set; }
        [XmlElement(ElementName = "RefrenceNumber", Namespace = "http://gateway.fanap.co.ir/")]
        public string RefrenceNumber { get; set; }
        [XmlElement(ElementName = "TransDate", Namespace = "http://gateway.fanap.co.ir/")]
        public string TransDate { get; set; }
        [XmlElement(ElementName = "Result", Namespace = "http://gateway.fanap.co.ir/")]
        public string Result { get; set; }
    }

    [XmlRoot(ElementName = "GetStatementResponse", Namespace = "http://gateway.fanap.co.ir/")]
    public class GetStatementResponse
    {
        [XmlElement(ElementName = "GetStatementResult", Namespace = "http://gateway.fanap.co.ir/")]
        public GetStatementResult GetStatementResult { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "GetStatementResponse", Namespace = "http://gateway.fanap.co.ir/")]
        public GetStatementResponse GetStatementResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Response
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }
}
