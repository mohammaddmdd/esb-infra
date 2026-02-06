using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchCustomerShahabCodeByCustomerNumber.Models
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.EsbSearchCustomerResultVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "searchCustomerVOs")]
        public SearchCustomer SearchCustomer { get; set; }
    }

    public class SearchCustomer
    {
        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }

        [XmlElement(ElementName = "shahab")]
        public string Shahab { get; set; }
    }
}