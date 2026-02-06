using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Test.ExternalActiveMqSwitch.Transfer
{
    [XmlRoot(ElementName = "PayOrderRM")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "Code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "referenceNumber")]
        public string ReferenceNumber { get; set; }
        [XmlElement(ElementName = "UnqReferenceNumber")]
        public string UnqReferenceNumber { get; set; }
        [XmlElement(ElementName = "Result")]
        public string Result { get; set; }
        [XmlElement(ElementName = "TransactionDate")]
        public string TransactionDate { get; set; }
        [XmlElement(ElementName = "Message")]
        public string Message { get; set; }
    }
}
