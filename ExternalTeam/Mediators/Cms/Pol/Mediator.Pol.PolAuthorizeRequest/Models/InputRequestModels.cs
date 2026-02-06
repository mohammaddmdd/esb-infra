using System.Xml.Serialization;

namespace Mediator.Pol.PolAuthorizeRequest.Models
{
    [XmlRoot(ElementName = "GroupHeader")]
    public class GroupHeader
    {
        [XmlElement(ElementName = "MessageId")]
        public string MessageId { get; set; }
        [XmlElement(ElementName = "CreationDateTime")]
        public string CreationDateTime { get; set; }
        [XmlElement(ElementName = "IssuerName")]
        public string IssuerName { get; set; }
        [XmlElement(ElementName = "ServiceType")]
        public string ServiceType { get; set; }
        [XmlElement(ElementName = "Method")]
        public string Method { get; set; }
    }

    [XmlRoot(ElementName = "Amount")]
    public class Amount
    {
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }
        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "Payment")]
    public class Payment
    {
        [XmlElement(ElementName = "CreditorIban")]
        public string CreditorIban { get; set; }
        [XmlElement(ElementName = "DebtorIban")]
        public string DebtorIban { get; set; }
        [XmlElement(ElementName = "Amount")]
        public Amount Amount { get; set; }
        [XmlElement(ElementName = "PaymentType")]
        public string PaymentType { get; set; }
        [XmlElement(ElementName = "PurposeCode")]
        public string PurposeCode { get; set; }
        [XmlElement(ElementName = "MandateReason")]
        public string MandateReason { get; set; }
        [XmlElement(ElementName = "TrackId")]
        public string TrackId { get; set; }
    }

    [XmlRoot(ElementName = "Document")]
    public class InputRequest
    {
        [XmlElement(ElementName = "GroupHeader")]
        public GroupHeader GroupHeader { get; set; }

        [XmlElement(ElementName = "Payment")]
        public Payment Payment { get; set; }

        [XmlAttribute(AttributeName = "xsi", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Xsi { get; set; }
    }
}
