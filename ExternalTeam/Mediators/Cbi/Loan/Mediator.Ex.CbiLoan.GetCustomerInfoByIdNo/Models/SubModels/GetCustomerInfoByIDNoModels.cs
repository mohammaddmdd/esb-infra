using System.Xml.Serialization;

namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIdNo.Models.SubModels
{
    [XmlRoot(ElementName = "GetCustomerInfoByIDNoResponse", Namespace = "http://tempuri.org/")]
    public class GetCustomerInfoByIDNoResponse
    {
        [XmlElement(ElementName = "GetCustomerInfoByIDNoResult", Namespace = "http://tempuri.org/")]
        public GetCustomerInfoByIDNoData GetCustomerInfoByIDNoResult { get; set; }
    }
}
