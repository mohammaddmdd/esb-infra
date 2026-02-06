using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.DeterminePodStatus.Models
{
    [XmlRoot(ElementName = "ictPodResultVO")]
    public class IctPodResultVO
    {
        [XmlElement(ElementName = "transactionNumber")]
        public string TransactionNumber { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.ach.valueobjects.ICTPodReturnVO")]
    public class ICTPodReturnVO : GeneralVO
    {
        [XmlElement(ElementName = "ictPodResultVO")]
        public IctPodResultVO IctPodResultVO { get; set; }
    }
}
