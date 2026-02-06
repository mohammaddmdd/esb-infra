using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.UnreceiveInstallmentOffline.Models
{
    [XmlRoot("com.fanap.business.loan.valueobjects.SearchLoanFileVO")]
    public class SearchLoanFileVO : GeneralVO
    {
        [XmlElement("number")]
        public string Number { get; set; }

        [XmlElement("title")]
        public string Title { get; set; }

        [XmlElement("installmentCount")]
        public string InstallmentCount { get; set; }

        [XmlElement("currencyName")]
        public string CurrencyName { get; set; }

        [XmlElement("currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }

        [XmlElement("fileState")]
        public string FileState { get; set; }

        [XmlElement("fileStatus")]
        public string FileStatus { get; set; }

        [XmlElement("customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement("customerName")]
        public string CustomerName { get; set; }
    }

    [XmlRoot("list")]
    public class ResponseModel
    {
        [XmlElement("com.fanap.business.loan.valueobjects.SearchLoanFileVO")]
        public SearchLoanFileVO LoanFiles { get; set; }
    }
}