using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Ard.ChangeFixedPassCId
{
    [XmlRoot(ElementName = "ChangePasswordWithCustomerNumberResult", Namespace = "http://baker.org/")]
    public class ChangePasswordWithCustomerNumberResult
    {
        [XmlElement(ElementName = "ResultCode", Namespace = "http://baker.org/")]
        public string ResultCode { get; set; }
        [XmlElement(ElementName = "Message", Namespace = "http://baker.org/")]
        public string Message { get; set; }
    }

    [XmlRoot(ElementName = "ChangePasswordWithCustomerNumberResponse", Namespace = "http://baker.org/")]
    public class ChangePasswordWithCustomerNumberResponse
    {
        [XmlElement(ElementName = "ChangePasswordWithCustomerNumberResult", Namespace = "http://baker.org/")]
        public ChangePasswordWithCustomerNumberResult ChangePasswordWithCustomerNumberResult { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "ChangePasswordWithCustomerNumberResponse", Namespace = "http://baker.org/")]
        public ChangePasswordWithCustomerNumberResponse ChangePasswordWithCustomerNumberResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }       
    }
}
