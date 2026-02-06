using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.ClientInfo.GetInterestPaidInfoRequest
{
    [XmlRoot(ElementName = "accountType")]
    public class AccountType
    {
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.AccountBenefitResVO")]
    public class AccountBenefitResVO
    {
        [XmlElement(ElementName = "accNum")]
        public string AccNum { get; set; }
        [XmlElement(ElementName = "IBAN")]
        public string IBAN { get; set; }
        [XmlElement(ElementName = "interestRate")]
        public string InterestRate { get; set; }
        [XmlElement(ElementName = "interestAmount")]
        public string InterestAmount { get; set; }
        [XmlElement(ElementName = "payDate")]
        public string PayDate { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "accountType")]
        public AccountType AccountType { get; set; }
    }

    [XmlRoot(ElementName = "accountBenefitResList")]
    public class AccountBenefitResList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.AccountBenefitResVO")]
        public List<AccountBenefitResVO> AccountBenefitResVO { get; set; }
    }

    [XmlRoot(ElementName = "entry")]
    public class Entry
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }

    [XmlRoot(ElementName = "otherValues")]
    public class OtherValues
    {
        [XmlElement(ElementName = "entry")]
        public Entry Entry { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.InterestPaidInfoVO")]
    public class InterestPaidInfoVO
    {
        [XmlElement(ElementName = "accountBenefitResList")]
        public AccountBenefitResList AccountBenefitResList { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public OtherValues OtherValues { get; set; }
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
