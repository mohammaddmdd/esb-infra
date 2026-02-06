using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.GuaranteeFileRemainingAmount.Models
{
    [XmlRoot(ElementName = "com.fanap.service.guarantee.dto.file.GuaranteeFileRemainingAmountExternalVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "remainingAmount")]
        public string RemainingAmount { get; set; }
    }

}