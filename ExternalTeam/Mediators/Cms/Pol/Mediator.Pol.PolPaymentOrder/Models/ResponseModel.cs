using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Pol.PolPaymentOrder.Models
{
    [XmlRoot(ElementName = "com.fanap.pol.valueobjects.service.response.transaction.PolPaymentOrderResponseVO")]
    public class Response
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "referenceNumber")]
        public string ReferenceNumber { get; set; }
    }
}
