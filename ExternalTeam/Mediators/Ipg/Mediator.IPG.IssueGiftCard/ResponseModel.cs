using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.IPG.IssueGiftCard
{

    [XmlRoot(ElementName = "PrintOnCardDataObj", Namespace = "http://gateway.fanap.co.ir/")]
    public class PrintOnCardDataObj
    {
        [XmlElement(ElementName = "Data", Namespace = "http://gateway.fanap.co.ir/")]
        public string Data { get; set; }
        [XmlElement(ElementName = "PosX", Namespace = "http://gateway.fanap.co.ir/")]
        public string PosX { get; set; }
        [XmlElement(ElementName = "PosY", Namespace = "http://gateway.fanap.co.ir/")]
        public string PosY { get; set; }
        [XmlElement(ElementName = "FontName", Namespace = "http://gateway.fanap.co.ir/")]
        public string FontName { get; set; }
        [XmlElement(ElementName = "FontSize", Namespace = "http://gateway.fanap.co.ir/")]
        public string FontSize { get; set; }
        [XmlElement(ElementName = "Alignment", Namespace = "http://gateway.fanap.co.ir/")]
        public string Alignment { get; set; }
        [XmlElement(ElementName = "FontStyle", Namespace = "http://gateway.fanap.co.ir/")]
        public string FontStyle { get; set; }
    }

    [XmlRoot(ElementName = "PrintOnCardDataList", Namespace = "http://gateway.fanap.co.ir/")]
    public class PrintOnCardDataList
    {
        [XmlElement(ElementName = "PrintOnCardDataObj", Namespace = "http://gateway.fanap.co.ir/")]
        public List<PrintOnCardDataObj> PrintOnCardDataObj { get; set; }
    }

    [XmlType("GiftCardObj")]
    [XmlRoot(ElementName = "anyType", Namespace = "http://gateway.fanap.co.ir/")]
    public class AnyType
    {
        [XmlElement(ElementName = "CardPAN", Namespace = "http://gateway.fanap.co.ir/")]
        public string CardPAN { get; set; }
        [XmlElement(ElementName = "Track1", Namespace = "http://gateway.fanap.co.ir/")]
        public string Track1 { get; set; }
        [XmlElement(ElementName = "Track2", Namespace = "http://gateway.fanap.co.ir/")]
        public string Track2 { get; set; }
        [XmlElement(ElementName = "Track3", Namespace = "http://gateway.fanap.co.ir/")]
        public string Track3 { get; set; }
        [XmlElement(ElementName = "Pin1", Namespace = "http://gateway.fanap.co.ir/")]
        public string Pin1 { get; set; }
        [XmlElement(ElementName = "Cvv2", Namespace = "http://gateway.fanap.co.ir/")]
        public string Cvv2 { get; set; }
        [XmlElement(ElementName = "ExpDate", Namespace = "http://gateway.fanap.co.ir/")]
        public string ExpDate { get; set; }
        [XmlElement(ElementName = "PrintOnCardDataList", Namespace = "http://gateway.fanap.co.ir/")]
        public PrintOnCardDataList PrintOnCardDataList { get; set; }
        [XmlAttribute(AttributeName = "type", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
        public string Type { get; set; }
    }

    [XmlRoot(ElementName = "ObjArray", Namespace = "http://gateway.fanap.co.ir/")]
    public class ObjArray
    {
        [XmlElement(ElementName = "anyType", Namespace = "http://gateway.fanap.co.ir/")]
        public List<AnyType> AnyType { get; set; }
    }

    [XmlRoot(ElementName = "IssueGiftCardResult", Namespace = "http://gateway.fanap.co.ir/")]
    public class IssueGiftCardResult
    {
        [XmlElement(ElementName = "IsSuccess", Namespace = "http://gateway.fanap.co.ir/")]
        public bool IsSuccess { get; set; }
        [XmlElement(ElementName = "ResultData", Namespace = "http://gateway.fanap.co.ir/")]
        public string ResultData { get; set; }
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

}