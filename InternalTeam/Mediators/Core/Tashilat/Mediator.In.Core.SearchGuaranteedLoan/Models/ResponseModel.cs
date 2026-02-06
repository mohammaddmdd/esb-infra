using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchGuaranteedLoan.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.SearchLoanFileVO")]
    public class SearchLoanFileVO : GeneralVO
    {
        [XmlElement(ElementName = "number")]
        public string Number { get; set; }

        [XmlElement(ElementName = "title")]
        public string Title { get; set; }

        [XmlElement(ElementName = "requestDate")]
        public string RequestDate { get; set; }

        [XmlElement(ElementName = "grantDate")]
        public string GrantDate { get; set; }

        [XmlElement(ElementName = "endDate")]
        public string EndDate { get; set; }

        [XmlElement(ElementName = "installmentCount")]
        public string InstallmentCount { get; set; }

        [XmlElement(ElementName = "loanTypeCode")]
        public string LoanTypeCode { get; set; }

        [XmlElement(ElementName = "loanTypeName")]
        public string LoanTypeName { get; set; }

        [XmlElement(ElementName = "approvedAmount")]
        public string ApprovedAmount { get; set; }

        [XmlElement(ElementName = "debtAmount")]
        public string DebtAmount { get; set; }

        [XmlElement(ElementName = "currencyName")]
        public string CurrencyName { get; set; }

        [XmlElement(ElementName = "currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }

        [XmlElement(ElementName = "fileState")]
        public string FileState { get; set; }

        [XmlElement(ElementName = "fileStatus")]
        public string FileStatus { get; set; }

        [XmlElement(ElementName = "remainingMainAmount")]
        public string RemainingMainAmount { get; set; }

        [XmlElement(ElementName = "customerName")]
        public string CustomerName { get; set; }

        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement(ElementName = "totalDebtAmount")]
        public string TotalDebtAmount { get; set; }

        [XmlElement(ElementName = "respiteSerial")]
        public string RespiteSerial { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.SearchLoanFileVO")]
        public List<SearchLoanFileVO> SearchLoanFileVO { get; set; }
    }
}