using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.DetachDocumentFromLoanFile.Models
{

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.DetachDocumentFromLoanFileVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "status")]
        public string Status { get; set; }

    }
}
