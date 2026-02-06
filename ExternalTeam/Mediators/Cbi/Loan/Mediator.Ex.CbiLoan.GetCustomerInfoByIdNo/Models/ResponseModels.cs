using Mediator.Ex.CbiLoan.GetCustomerInfoByIdNo.Models.SubModels;
using System.Xml.Serialization;

namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIdNo.Models
{
    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Response
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public BodyResponse Body { get; set; }
    }
}
