using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Cms.ExtendCardExpireDate.Models
{

    [XmlRoot(ElementName = "docNumbers")]
    public class DocNumbers
    {
        [XmlElement(ElementName = "string")]
        public string String { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.response.ExtendCardExpireDateResponseVO")]
    public class ExtendCardExpireDateResponseVO
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; } = "";
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; } = "";
        [XmlElement(ElementName = "PAN__PART1")]
        public string Pan__Part1 { get; set; } = "";
        [XmlElement(ElementName = "PAN__PART2")]
        public string Pan__Part2 { get; set; } = "";
        [XmlElement(ElementName = "PAN__PART3")]
        public string Pan__Part3 { get; set; } = "";
        [XmlElement(ElementName = "PAN__PART4")]
        public string Pan__Part4 { get; set; } = "";
        [XmlElement(ElementName = "CVV2")]
        public string Cvv2 { get; set; } = "";
        [XmlElement(ElementName = "track1")]
        public string Track1 { get; set; } = "";
        [XmlElement(ElementName = "track2")]
        public string Track2 { get; set; } = "";
        [XmlElement(ElementName = "track3")]
        public string Track3 { get; set; } = "";
        [XmlElement(ElementName = "issueDate")]
        public string IssueDate { get; set; } = "";
        [XmlElement(ElementName = "expireDate")]
        public string ExpireDate { get; set; } = "";
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; } = "";
        [XmlElement(ElementName = "branchName")]
        public string BranchName { get; set; } = "";
        [XmlElement(ElementName = "AccountType")]
        public string AccountType { get; set; } = "";

        [XmlElement(ElementName = "track1AdditionalField")]
        public string Track1AdditionalField { get; set; } = "";
        [XmlElement(ElementName = "track3AdditionalField")]
        public string Track3AdditionalField { get; set; } = "";
        [XmlElement(ElementName = "PAN")]
        public string Pan { get; set; } = "";
        [XmlElement(ElementName = "CRN")]
        public string Crn { get; set; } = "";
        [XmlElement(ElementName = "Crmno")]
        public string Crmno { get; set; } = "";
        [XmlElement(ElementName = "cifNO")]
        public string Cifno { get; set; } = "";
        [XmlElement(ElementName = "englishName")]
        public string EnglishName { get; set; } = "";
        [XmlElement(ElementName = "persianName")]
        public string PersianName { get; set; } = "";
        [XmlElement(ElementName = "nationalId")]
        public string NationalId { get; set; } = "";
        [XmlElement(ElementName = "cardGroupName")]
        public string CardGroupName { get; set; } = "";
        [XmlElement(ElementName = "docNumbers")]
        public List<DocNumbers> DocNumbers { get; set; }
        [XmlElement(ElementName = "cardState")]
        public string CardState { get; set; } = "";
        [XmlElement(ElementName = "extensionType")]
        public string ExtensionType { get; set; } = "";
        [XmlElement(ElementName = "pinBlockChanged")]
        public bool PinBlockChanged { get; set; } = false;
        [XmlElement(ElementName = "pin2BlockChanged")]
        public bool Pin2BlockChanged { get; set; } = false;
        [XmlElement(ElementName = "enforcingBranchId")]
        public string EnforcingBranchId { get; set; } = "";
        [XmlElement(ElementName = "address")]
        public string Address { get; set; } = "";
        [XmlElement(ElementName = "Pin1")]
        public string Pin1 { get; set; } = "";
        [XmlElement(ElementName = "Pin2")]
        public string Pin2 { get; set; } = "";
        [XmlElement(ElementName = "Pin1_Part2")]
        public string Pin1_Part2 { get; set; } = "";
        [XmlElement(ElementName = "Pin2_Part2")]
        public string Pin2_Part2 { get; set; } = "";
        [XmlElement(ElementName = "MaknaCode")]
        public string MaknaCode { get; set; } = "";
        [XmlElement(ElementName = "BonCardText")]
        public string BonCardText { get; set; } = "";
        [XmlElement(ElementName = "postalCode")]
        public string PostalCode { get; set; } = "";
        [XmlElement(ElementName = "mobileNumber")]
        public string MobileNumber { get; set; } = "";
        [XmlElement(ElementName = "confirmationCode")]
        public string ConfirmationCode { get; set; } = "";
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

    }

}
