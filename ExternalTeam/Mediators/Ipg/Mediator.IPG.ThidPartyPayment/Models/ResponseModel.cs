using System.Xml.Serialization;

namespace Mediator.IPG.ThidPartyPayment.Models
{
    [XmlRoot(ElementName = "ActionResult", Namespace = "http://gateway.fanap.co.ir/")]
    public class Response
    {
        [XmlElement(ElementName = "IsSuccess", Namespace = "http://gateway.fanap.co.ir/")]
        public bool IsSuccess { get; set; }
        [XmlElement(ElementName = "ResultData", Namespace = "http://gateway.fanap.co.ir/")]
        //public object ResultData { get; set; }")]
        public string ResultData { get; set; }
        [XmlElement(ElementName = "Message", Namespace = "http://gateway.fanap.co.ir/")]
        public string Message { get; set; }
        [XmlElement(ElementName = "SeqNumber", Namespace = "http://gateway.fanap.co.ir/")]
        public string SeqNumber { get; set; }
        [XmlElement(ElementName = "RefrenceNumber", Namespace = "http://gateway.fanap.co.ir/")]
        public string ReferenceNumber { get; set; }
        [XmlElement(ElementName = "Result", Namespace = "http://gateway.fanap.co.ir/")]
        public string Result { get; set; }
        [XmlElement(ElementName = "TransDate", Namespace = "http://gateway.fanap.co.ir/")]
        public string TransDate { get; set; }
    }

}
