using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.ElectronicBillFinalizeNotif.Models
{
    [XmlRoot(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.bill.ElectronicBillFinalizeNotifyVO")]
    public class ElectronicBillFinalizeNotifyVO : GeneralVO
    {
        [XmlElement(ElementName = "responseMessage")]
        public string ResponseMessage { get; set; }

    }
}
