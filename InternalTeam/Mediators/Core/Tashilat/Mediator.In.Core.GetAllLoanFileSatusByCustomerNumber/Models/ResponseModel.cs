using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetAllLoanFileSatusByCustomerNumber.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.uivo.file.file.LoanFileStatusInformationVO")]
    public class LoanFileStatusInformationVO
    {
        [XmlElement(ElementName = "fileNumber")]
        public string FileNumber { get; set; }
        [XmlElement(ElementName = "status")]
        public string Status { get; set; }
        [XmlElement(ElementName = "statusCode")]
        public string StatusCode { get; set; }
    }

    [XmlRoot(ElementName = "loanFileInformations")]
    public class LoanFileInformations
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.uivo.file.file.LoanFileStatusInformationVO")]
        public List<LoanFileStatusInformationVO> LoanFileStatusInformationVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.uivo.file.file.LoanFileStatusVOByCustomerNumber")]
    public class LoanFileStatusVOByCustomerNumber
    {
        [XmlElement(ElementName = "hasLoanFile")]
        public bool HasLoanFile { get; set; }
        [XmlElement(ElementName = "loanFileInformations")]
        public LoanFileInformations LoanFileInformations { get; set; }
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

