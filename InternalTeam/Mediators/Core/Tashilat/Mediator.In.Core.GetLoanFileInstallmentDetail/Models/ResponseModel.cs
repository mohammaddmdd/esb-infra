using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetLoanFileInstallmentDetail.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.GetLoanFileInstallmentDetailVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "installmentCount")]
        public string InstallmentCount { get; set; }
        [XmlElement(ElementName = "payedInstallmentCount")]
        public string PayedInstallmentCount { get; set; }
        [XmlElement(ElementName = "postPonedInstallmentCount")]
        public string PostPonedInstallmentCount { get; set; }
        [XmlElement(ElementName = "payedAmount")]
        public string PayedAmount { get; set; }
        [XmlElement(ElementName = "debtRemainingAmount")]
        public string DebtRemainingAmount { get; set; }
    }
}
