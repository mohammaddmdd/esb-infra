using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Mediator.CoreIntg.SearchCurrentLoanFilesByNationalCode
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.CustomerLoanFileInfoVO")]
    public class CustomerLoanFileInfoVO
    {
        [XmlElement(ElementName = "customerName")]
        public string CustomerName { get; set; }
        [XmlElement(ElementName = "fileNumber")]
        public string FileNumber { get; set; }
        [XmlElement(ElementName = "loanTypeCode")]
        public string LoanTypeCode { get; set; }
        [XmlElement(ElementName = "loanTypeName")]
        public string LoanTypeName { get; set; }
        [XmlElement(ElementName = "approvedAmount")]
        public string ApprovedAmount { get; set; }
        [XmlElement(ElementName = "interestAmount")]
        public string InterestAmount { get; set; }
        [XmlElement(ElementName = "interestRate")]
        public string InterestRate { get; set; }
        [XmlElement(ElementName = "branchName")]
        public string BranchName { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "grantDate")]
        public string GrantDate { get; set; }
        [XmlElement(ElementName = "endDate")]
        public string EndDate { get; set; }
        [XmlElement(ElementName = "installmentCount")]
        public string InstallmentCount { get; set; }
        [XmlElement(ElementName = "installmentAmount")]
        public string InstallmentAmount { get; set; }
        [XmlElement(ElementName = "installmentPeriod")]
        public string InstallmentPeriod { get; set; }
        [XmlElement(ElementName = "firstDeliveryDate")]
        public string FirstDeliveryDate { get; set; }
        [XmlElement(ElementName = "grantDepositNumber")]
        public string GrantDepositNumber { get; set; }
    }

    [XmlRoot(ElementName = "customerLoanFilesInfo")]
    public class CustomerLoanFilesInfo
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.CustomerLoanFileInfoVO")]
        public List<CustomerLoanFileInfoVO> CustomerLoanFileInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.CustomerLoanFileReturnVO")]
    public class CustomerLoanFileReturnVO
    {
        [XmlElement(ElementName = "customerLoanFilesInfo")]
        public CustomerLoanFilesInfo CustomerLoanFilesInfo { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public string OtherValues { get; set; }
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