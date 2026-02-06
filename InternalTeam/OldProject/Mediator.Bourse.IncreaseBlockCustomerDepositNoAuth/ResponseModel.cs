using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Bourse.IncreaseBlockCustomerDepositNoAuth
{
    [XmlRoot(ElementName = "IncreaseBlockCustomerDepositWithoutAuthenticationResponse", Namespace = "http://tempuri.org/")]
    public class IncreaseBlockCustomerDeposit
    {
        [XmlElement(ElementName = "IncreaseBlockCustomerDepositWithoutAuthenticationResult", Namespace = "http://tempuri.org/")]
        public string IncreaseBlockCustomer { get; set; }

    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "IncreaseBlockCustomerDepositWithoutAuthenticationResponse", Namespace = "http://tempuri.org/")]
        public IncreaseBlockCustomerDeposit IncreaseBlock { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }       
    }
    public class Response
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string Data { get; set; }
        public int? MessageCode { get; set; }
    }
}
