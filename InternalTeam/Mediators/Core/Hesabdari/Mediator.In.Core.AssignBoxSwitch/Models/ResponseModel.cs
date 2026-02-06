using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.AssignBoxSwitch.Models
{
    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.AccountVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "accountNumber")]
        public string AccountNumber { get; set; }
        [XmlElement(ElementName = "creditor")]
        public string Creditor { get; set; }
        [XmlElement(ElementName = "branchId")]
        public string BranchId { get; set; }
    }
}
