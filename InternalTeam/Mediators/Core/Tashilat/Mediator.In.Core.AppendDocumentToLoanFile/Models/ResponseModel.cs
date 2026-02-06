using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;


namespace Mediator.In.Core.AppendDocumentToLoanFile.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.AppendDocumentToLoanFileVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "status")]
        public string Status { get; set; }
    }
}