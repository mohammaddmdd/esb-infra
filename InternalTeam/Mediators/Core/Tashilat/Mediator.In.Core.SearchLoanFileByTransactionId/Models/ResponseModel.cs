using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchLoanFileByTransactionId.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.SearchLoanFileVO")]
    public class SearchLoanFileVO : GeneralVO
    {
        [XmlElement(ElementName = "number")]
        public string Number { get; set; }
        [XmlElement(ElementName = "transactionNumber")]
        public string TransactionNumber { get; set; }
    }

}
