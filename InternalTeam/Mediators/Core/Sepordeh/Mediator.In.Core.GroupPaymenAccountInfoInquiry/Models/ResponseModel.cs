using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;
namespace Mediator.In.Core.GroupPaymenAccountInfoInquiry.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.GroupPaymentAccountInfoInquiryVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "accountNumber")]
        public string AccountNumber { get; set; }
        [XmlElement(ElementName = "ownerType")]
        public string OwnerType { get; set; }
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
    }
}
