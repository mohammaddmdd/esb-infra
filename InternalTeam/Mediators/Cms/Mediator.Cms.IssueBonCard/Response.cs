using System.Xml.Serialization;

namespace Mediator.Cms.IssueBonCard
{
    [XmlRoot(ElementName = "docNumbers")]
    public class DocNumbers
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.response.IssueBonCardResponseVO")]
    public class IssueBonCardResponseVO
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "PAN__PART1")]
        public string PAN_PART1 { get; set; }
        [XmlElement(ElementName = "PAN__PART2")]
        public string PAN_PART2 { get; set; }
        [XmlElement(ElementName = "PAN__PART3")]
        public string PAN_PART3 { get; set; }
        [XmlElement(ElementName = "PAN__PART4")]
        public string PAN_PART4 { get; set; }
        [XmlElement(ElementName = "CVV2")]
        public string CVV2 { get; set; }
        [XmlElement(ElementName = "track1")]
        public string TRACK1 { get; set; }
        [XmlElement(ElementName = "track2")]
        public string TRACK2 { get; set; }
        [XmlElement(ElementName = "track3")]
        public string TRACK3 { get; set; }
        [XmlElement(ElementName = "issueDate")]
        public string IssueDate { get; set; }
        [XmlElement(ElementName = "expireDate")]
        public string ExpireDate { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "branchName")]
        public string BranchName { get; set; }
        [XmlElement(ElementName = "PAN")]
        public string PAN { get; set; }
        [XmlElement(ElementName = "CRN")]
        public string CRN { get; set; }
        [XmlElement(ElementName = "CRMNO")]
        public string CRMNO { get; set; }
        [XmlElement(ElementName = "accountType")]
        public string AccountType { get; set; }
        [XmlElement(ElementName = "cifNO")]
        public string CifNo { get; set; }
        [XmlElement(ElementName = "englishName")]
        public string EnglishName { get; set; }
        [XmlElement(ElementName = "persianName")]
        public string PersianName { get; set; }
        [XmlElement(ElementName = "cardGroupName")]
        public string CardGroupName { get; set; }
        [XmlElement(ElementName = "enforcingBranchCode")]
        public string EnforcingBranchCode { get; set; }
        [XmlElement(ElementName = "docNumbers")]
        public DocNumbers DocNumbers { get; set; }
        [XmlElement(ElementName = "organizationName")]
        public string OrganizationName { get; set; }
        [XmlElement(ElementName = "mainAccountNumber")]
        public string MainAccountNumber { get; set; }
        [XmlElement(ElementName = "nationalId")]
        public string NationalId { get; set; }
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "bonCardText")]
        public string BonCardText { get; set; }
    }
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.ResponseVO")]
    public class FailedResponseModel
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
    }
}
