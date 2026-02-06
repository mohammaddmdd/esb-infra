using System.Xml.Serialization;

namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIdNo.Models.SubModels
{
    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class BodyResponse
    {
        [XmlElement(ElementName = "GetCustomerInfoByIDNoResponse", Namespace = "http://tempuri.org/")]
        public GetCustomerInfoByIDNoResponse GetCustomerInfoByIDNoResponse { get; set; }
    }
}
