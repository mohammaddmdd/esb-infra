using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.NewDepositTransaction.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.AmlBillReportVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "reportContent")]
        public string ReportContent { get; set; }
    }
}
