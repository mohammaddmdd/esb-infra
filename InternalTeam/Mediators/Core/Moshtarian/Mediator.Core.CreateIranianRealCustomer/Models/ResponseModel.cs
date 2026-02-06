using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.Core.CreateIranianRealCustomer.Models
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchCustomerVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement(ElementName = "updateCellPhoneVerificationStatus")]
        public string UpdateCellPhoneVerificationStatus { get; set; }

        [XmlElement(ElementName = "verifiedCellPhoneNumber")]
        public string VerifiedCellPhoneNumber { get; set; }

        [XmlElement(ElementName = "isEnable")]
        public string IsEnable { get; set; }
    }
}