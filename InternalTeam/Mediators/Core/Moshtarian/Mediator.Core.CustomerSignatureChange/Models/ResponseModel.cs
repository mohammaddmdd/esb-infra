using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.Core.CustomerSignatureChange.Models
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.CustomerDocsVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement(ElementName = "identificationDocsId")]
        public string IdentificationDocsId { get; set; }
    }
}