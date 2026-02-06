using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.IPG.GetTextOnGiftCardList
{
    [XmlType("TextOnGiftCardObj")]
    [XmlRoot(ElementName = "anyType", Namespace = "http://gateway.fanap.co.ir/")]
    public class AnyType
    {
        [XmlElement(ElementName = "TextCode", Namespace = "http://gateway.fanap.co.ir/")]
        public string TextCode { get; set; }
        [XmlElement(ElementName = "TextString", Namespace = "http://gateway.fanap.co.ir/")]
        public string TextString { get; set; }
    }

    [XmlRoot(ElementName = "ObjArray", Namespace = "http://gateway.fanap.co.ir/")]
    public class ObjArray
    {
        [XmlElement(ElementName = "anyType", Namespace = "http://gateway.fanap.co.ir/")]
        public List<AnyType> AnyType { get; set; }
    }

    [XmlRoot(ElementName = "GetTextOnGiftCardListResult", Namespace = "http://gateway.fanap.co.ir/")]
    public class GetTextOnGiftCardListResult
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
        [XmlElement(ElementName = "Result", Namespace = "http://gateway.fanap.co.ir/")]
        public string Result { get; set; }
    }

    [XmlRoot(ElementName = "GetTextOnGiftCardListResponse", Namespace = "http://gateway.fanap.co.ir/")]
    public class GetTextOnGiftCardListResponse
    {
        [XmlElement(ElementName = "GetTextOnGiftCardListResult", Namespace = "http://gateway.fanap.co.ir/")]
        public GetTextOnGiftCardListResult GetTextOnGiftCardListResult { get; set; }
        [XmlAttribute(AttributeName = "xmlns")]
        public string Xmlns { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "GetTextOnGiftCardListResponse", Namespace = "http://gateway.fanap.co.ir/")]
        public GetTextOnGiftCardListResponse GetTextOnGiftCardListResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
        [XmlAttribute(AttributeName = "soap", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Soap { get; set; }
        [XmlAttribute(AttributeName = "xsi", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Xsi { get; set; }
        [XmlAttribute(AttributeName = "xsd", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Xsd { get; set; }
    }

}
