using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.AddSignatureFormulaToDeposit.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.AddSignatureFormulaToDepositVO")]
    public class AddSignatureFormulaToDepositVO
    {
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public otherValues OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }
}
