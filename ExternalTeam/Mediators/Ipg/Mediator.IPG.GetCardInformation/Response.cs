using System.Xml.Serialization;

namespace Mediator.IPG.GetCardInformation
{
    //public class Response
    //{
    //    public bool IsSuccess { get; set; }
    //    public ObjArray ObjArray { get; set; }
    //    public string Message { get; set; }
    //    public int SeqNumber { get; set; }
    //    public long RefrenceNumber { get; set; }
    //    public string TransDate { get; set; }
    //    public string Result { get; set; }
    //}


    //public class ObjArray
    //{
    //    public  AnyType anyType { get; set; }
    //}


    //[XmlType("Account")]
    //public class  AnyType
    //{
    //    public ulong AccountInfo { get; set; }
    //    public byte Type { get; set; }
    //    [XmlArrayItem("Balance", IsNullable = false)]
    //    public Balance[] Balances { get; set; }
    //    public string MainType { get; set; }
    //    public byte Kind { get; set; }
    //}


    //public class  Balance
    //{
    //    public decimal BalanceAmount { get; set; }
    //    public ushort Currency { get; set; }
    //    public byte Type { get; set; }
    //    public string MainType { get; set; }
    //    public string Kind { get; set; }
    //}


    [XmlRoot(ElementName = "ResultData", Namespace = "http://gateway.fanap.co.ir/")]
    public class ResultData
    {
        [XmlAttribute(AttributeName = "type", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
        public string Type { get; set; }
        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "GetCardInformationResult", Namespace = "http://gateway.fanap.co.ir/")]
    public class GetCardInformationResult
    {
        [XmlElement(ElementName = "IsSuccess", Namespace = "http://gateway.fanap.co.ir/")]
        public string IsSuccess { get; set; }
        [XmlElement(ElementName = "ResultData", Namespace = "http://gateway.fanap.co.ir/")]
        public ResultData ResultData { get; set; }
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

    [XmlRoot(ElementName = "GetCardInformationResponse", Namespace = "http://gateway.fanap.co.ir/")]
    public class GetCardInformationResponse
    {
        [XmlElement(ElementName = "GetCardInformationResult", Namespace = "http://gateway.fanap.co.ir/")]
        public GetCardInformationResult GetCardInformationResult { get; set; }
        [XmlAttribute(AttributeName = "xmlns")]
        public string Xmlns { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "GetCardInformationResponse", Namespace = "http://gateway.fanap.co.ir/")]
        public GetCardInformationResponse GetCardInformationResponse { get; set; }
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


