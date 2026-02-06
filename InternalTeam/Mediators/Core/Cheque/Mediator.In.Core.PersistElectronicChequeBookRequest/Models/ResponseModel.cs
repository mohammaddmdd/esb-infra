using System.Xml.Serialization;

namespace Mediator.In.Core.PersistElectronicChequeBookRequest.Models
{
    [XmlRoot(ElementName = "accountOwners")]
    public class AccountOwners
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }
    [XmlRoot(ElementName = "signers")]
    public class Signers
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }
    [XmlRoot(ElementName = "com.fanap.business.cheque.chakad.dto.ElectronicChequeBookIssueResponseVO")]
    public class Response
    {
        [XmlElement(ElementName = "coreRequestId")]
        public string CoreRequestId { get; set; }
        [XmlElement(ElementName = "bankCode")]
        public string BankCode { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "iban")]
        public string Iban { get; set; }
        [XmlElement(ElementName = "pageCount")]
        public int PageCount { get; set; }
        [XmlElement(ElementName = "accountOwners")]
        public AccountOwners AccountOwners { get; set; }
        [XmlElement(ElementName = "signers")]
        public Signers Signers { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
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
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }
}