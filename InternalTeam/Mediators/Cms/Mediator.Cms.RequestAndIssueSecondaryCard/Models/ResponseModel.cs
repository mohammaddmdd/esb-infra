using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Cms.RequestAndIssueSecondaryCard.Models
{
    [XmlRoot(ElementName = "docNumbers")]
    public class DocNumbers
    {
        [XmlElement(ElementName = "string")]
        public string String { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.EmbossFileResponseVO")]
    public class EmbossFileResponseVO
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "PAN__PART1")]
        public string PAN__PART1 { get; set; }
        [XmlElement(ElementName = "PAN__PART2")]
        public string PAN__PART2 { get; set; }
        [XmlElement(ElementName = "PAN__PART3")]
        public string PAN__PART3 { get; set; }
        [XmlElement(ElementName = "PAN__PART4")]
        public string PAN__PART4 { get; set; }
        [XmlElement(ElementName = "CVV2")]
        public string CVV2 { get; set; }
        [XmlElement(ElementName = "track1")]
        public string Track1 { get; set; }
        [XmlElement(ElementName = "track2")]
        public string Track2 { get; set; }
        [XmlElement(ElementName = "track3")]
        public string Track3 { get; set; }
        [XmlElement(ElementName = "issueDate")]
        public string IssueDate { get; set; }
        [XmlElement(ElementName = "expireDate")]
        public string ExpireDate { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "branchName")]
        public string BranchName { get; set; }
        [XmlElement(ElementName = "track1AdditionalField")]
        public string Track1AdditionalField { get; set; }
        [XmlElement(ElementName = "track3AdditionalField")]
        public string Track3AdditionalField { get; set; }
        [XmlElement(ElementName = "PAN")]
        public string PAN { get; set; }
        [XmlElement(ElementName = "CRN")]
        public string CRN { get; set; }
        [XmlElement(ElementName = "CRMNO")]
        public string CRMNO { get; set; }
        [XmlElement(ElementName = "cifNO")]
        public string CifNO { get; set; }
        [XmlElement(ElementName = "englishName")]
        public string EnglishName { get; set; }
        [XmlElement(ElementName = "persianName")]
        public string PersianName { get; set; }
        [XmlElement(ElementName = "nationalId")]
        public string NationalId { get; set; }
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "cardGroupName")]
        public string CardGroupName { get; set; }
        [XmlElement(ElementName = "maknaCode")]
        public string MaknaCode { get; set; }
        [XmlElement(ElementName = "postalCode")]
        public string PostalCode { get; set; }
        [XmlElement(ElementName = "mobileNumber")]
        public string MobileNumber { get; set; }
        [XmlElement(ElementName = "confirmationCode")]
        public string ConfirmationCode { get; set; }
        [XmlElement(ElementName = "docNumbers")]
        public List<DocNumbers> DocNumbers { get; set; }
    }



    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.ResponseVO")]
    public class ResponseVO
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
    }
}
