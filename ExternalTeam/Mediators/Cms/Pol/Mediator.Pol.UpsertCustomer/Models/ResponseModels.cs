using System.Xml.Serialization;
using System;
using System.Collections.Generic;

namespace Mediator.Pol.UpsertCustomer.Models
{
    [XmlRoot(ElementName = "customerDTO")]
    public class CustomerDTO
    {
        [XmlElement(ElementName = "firstName")]
        public string FirstName { get; set; }
        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }
        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }
        [XmlElement(ElementName = "ibanNumber")]
        public string IbanNumber { get; set; }
        [XmlElement(ElementName = "state")]
        public string State { get; set; }
        [XmlElement(ElementName = "ibanState")]
        public string IbanState { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.polPay.customer.dto.CustomerResponseDTO")]
    public class Response
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "customerDTO")]
        public CustomerDTO CustomerDTO { get; set; }
    }


}
