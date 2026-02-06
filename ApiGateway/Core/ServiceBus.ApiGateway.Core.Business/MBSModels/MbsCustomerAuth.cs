using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ServiceBus.ApiGateway.Core.Business.MBSModels
{
    [XmlRoot(ElementName = "AuthenticateByCustomerNumberResult", Namespace = "http://baker.org/")]
    public class AuthenticateByCustomerNumberResult
    {
        [XmlElement(ElementName = "ResultCode", Namespace = "http://baker.org/")]
        public string ResultCode { get; set; }
        [XmlElement(ElementName = "Message", Namespace = "http://baker.org/")]
        public string Message { get; set; }
    }

    [XmlRoot(ElementName = "AuthenticateByCustomerNumberResponse", Namespace = "http://baker.org/")]
    public class AuthenticateByCustomerNumberResponse
    {
        [XmlElement(ElementName = "AuthenticateByCustomerNumberResult", Namespace = "http://baker.org/")]
        public AuthenticateByCustomerNumberResult AuthenticateByCustomerNumberResult { get; set; }
        [XmlAttribute(AttributeName = "xmlns")]
        public string Xmlns { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class CustomerBody
    {
        [XmlElement(ElementName = "AuthenticateByCustomerNumberResponse", Namespace = "http://baker.org/")]
        public AuthenticateByCustomerNumberResponse AuthenticateByCustomerNumberResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class ResponseCustomerModel
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public CustomerBody Body { get; set; }
        [XmlAttribute(AttributeName = "soap", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Soap { get; set; }
        [XmlAttribute(AttributeName = "xsi", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Xsi { get; set; }
        [XmlAttribute(AttributeName = "xsd", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Xsd { get; set; }
    }
}
