using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Cms.GetCardInformation.Models
{
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardInfoVO")]
    public class CardInfoVO
    {
        public CardInfoVO()
        {
            //SubsidiaryAccountNumbers = new SubsidiaryAccountNumbers
            //{
            //    String = new List<string>()
            //};
        }

        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }

        [XmlElement(ElementName = "message")]
        public string Message { get; set; }

        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }

        [XmlElement(ElementName = "customerFullName")]
        public string CustomerFullName { get; set; }

        [XmlElement(ElementName = "cardState")]
        public string CardState { get; set; }

        [XmlElement(ElementName = "mainAccountNumber")]
        public string MainAccountNumber { get; set; }

        [XmlElement(ElementName = "accountType")]
        public string AccountType { get; set; }

        [XmlElement(ElementName = "nin")]
        public string Nin { get; set; }

        [XmlElement(ElementName = "address")]
        public string Address { get; set; }

        [XmlElement(ElementName = "mobile")]
        public string Mobile { get; set; }

        [XmlElement(ElementName = "cardType")]
        public string CardType { get; set; }

        [XmlElement(ElementName = "subsidiaryAccountNumbers")]
        public SubsidiaryAccountNumbers SubsidiaryAccountNumbers { get; set; } = new SubsidiaryAccountNumbers();

        [XmlElement(ElementName = "cardOwnerCustomerNumber")]
        public string CardOwnerCustomerNumber { get; set; }

        [XmlElement(ElementName = "cardHolderCustomerNumber")]
        public string CardHolderCustomerNumber { get; set; }

        [XmlElement(ElementName = "issueDate")]
        public string IssueDate { get; set; }

        [XmlElement(ElementName = "expireDate")]
        public string ExpireDate { get; set; }

        [XmlElement(ElementName = "creditLimit")]
        public string CreditLimit { get; set; }

        [XmlElement(ElementName = "openToBuy")]
        public string OpenToBuy { get; set; }

        [XmlElement(ElementName = "isSupplementary")]
        public bool IsSupplementary { get; set; }

        [XmlElement(ElementName = "branchName")]
        public string BranchName { get; set; }

        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }

        [XmlElement(ElementName = "pin2State")]
        public string Pin2State { get; set; }

        [XmlElement(ElementName = "pin2ValidationType")]
        public string Pin2ValidationType { get; set; }

        [XmlElement(ElementName = "cardGroupName")]
        public string CardGroupName { get; set; }

        [XmlElement(ElementName = "cardServiceProfileDesc")]
        public string CardServiceProfileDesc { get; set; }

        [XmlElement(ElementName = "passwordRetriedCount")]
        public string PasswordRetriedCount { get; set; }

        [XmlElement(ElementName = "changeStateCauseDesc")]
        public string ChangeStateCauseDesc { get; set; }

        [XmlElement(ElementName = "feeProfileName")]
        public string FeeProfileName { get; set; }

        [XmlElement(ElementName = "physicalCardState")]
        public string PhysicalCardState { get; set; }

        [XmlElement(ElementName = "cardOwnerFullName")]
        public string CardOwnerFullName { get; set; }

        [XmlElement(ElementName = "CVV2")]
        public string Cvv2 { get; set; }
        [XmlElement(ElementName = "hasPinBlock1")]
        public bool HasPinBlock { get; set; }
        [XmlElement(ElementName = "pin1State")]
        public int Pin1State { get; set; }
        [XmlElement(ElementName = "pin1ValidationType")]
        public int Pin1ValidationType { get; set; }

        [XmlElement(ElementName = "cardGroupCode")]
        public int CardGroupCode { get; set; }

    }

    [XmlRoot(ElementName = "subsidiaryAccountNumbers")]
    public class SubsidiaryAccountNumbers
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; } = new List<string>();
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
    public class SubAccountNumbers
    {
        public string SubAccountNumber { get; set; }
    }
}
