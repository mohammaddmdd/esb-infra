using System.Xml.Serialization;

namespace Mediator.Ex.Ipg.Charge.TopUpPayment
{
    [XmlRoot(ElementName = "ChargeTopupPaymentResult", Namespace = "http://gateway.fanap.co.ir/")]
    public class ChargeTopupPaymentResult
    {
        [XmlElement(ElementName = "IsSuccess", Namespace = "http://gateway.fanap.co.ir/")]
        public bool IsSuccess { get; set; }
        [XmlElement(ElementName = "ResultData", Namespace = "http://gateway.fanap.co.ir/")]
        public string ResultData { get; set; }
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

    [XmlRoot(ElementName = "ChargeTopupPaymentResponse", Namespace = "http://gateway.fanap.co.ir/")]
    public class ChargeTopupPaymentResponse
    {
        [XmlElement(ElementName = "ChargeTopupPaymentResult", Namespace = "http://gateway.fanap.co.ir/")]
        public ChargeTopupPaymentResult ChargeTopupPaymentResult { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "ChargeTopupPaymentResponse", Namespace = "http://gateway.fanap.co.ir/")]
        public ChargeTopupPaymentResponse ChargeTopupPaymentResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }
}
