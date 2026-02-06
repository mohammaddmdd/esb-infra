using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.AddSanction.Models
{

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.SearchLoanFileVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "number")]
        public string Number { get; set; }
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
        [XmlElement(ElementName = "requestDate")]
        public string RequestDate { get; set; }
        [XmlElement(ElementName = "requestedDuration")]
        public string RequestedDuration { get; set; }
        [XmlElement(ElementName = "loanTypeCode")]
        public string LoanTypeCode { get; set; }
        [XmlElement(ElementName = "loanTypeName")]
        public string LoanTypeName { get; set; }
        [XmlElement(ElementName = "requestedAmount")]
        public string RequestedAmount { get; set; }
        [XmlElement(ElementName = "currencyName")]
        public string CurrencyName { get; set; }
        [XmlElement(ElementName = "currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }
        [XmlElement(ElementName = "fileState")]
        public string FileState { get; set; }
        [XmlElement(ElementName = "fileStatus")]
        public string FileStatus { get; set; }
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "customerName")]
        public string CustomerName { get; set; }
        [XmlElement(ElementName = "installmentVOs")]
        public string InstallmentVOs { get; set; }
        [XmlElement(ElementName = "manualId")]
        public string ManualId { get; set; }

    }

    [XmlRoot(ElementName = "list")]
    public class List
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.SearchLoanFileVO")]
        public List<ResponseModel> ResponseModel { get; set; }
    }

}
