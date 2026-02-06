using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.CIF.TransferSepahAccount
{
        [XmlRoot(ElementName = "accountType")]
        public class AccountType
        {
            [XmlElement(ElementName = "description")]
            public string Description { get; set; }
            [XmlElement(ElementName = "code")]
            public string Code { get; set; }
        }

        [XmlRoot(ElementName = "accountStatus")]
        public class AccountStatus
        {
            [XmlElement(ElementName = "name")]
            public string Name { get; set; }
            [XmlElement(ElementName = "description")]
            public string Description { get; set; }
            [XmlElement(ElementName = "code")]
            public string Code { get; set; }
        }

    [XmlRoot(ElementName = "accountOwnershipType")]
    public class AccountOwnershipType
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }

    [XmlRoot(ElementName = "AccountHaveSupportType")]
    public class AccountHaveSupportType
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }

    [XmlRoot(ElementName = "RightOfWithdrawalType")]
    public class RightOfWithdrawalType
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.AccountVO")]
    public class AccountVO
    {
        [XmlElement(ElementName = "accNum")]
        public string AccNum { get; set; }
        [XmlElement(ElementName = "iban")]
        public string Iban { get; set; }
        [XmlElement(ElementName = "accountType")]
        public AccountType AccountType { get; set; }
        [XmlElement(ElementName = "createDate")]
        public string CreateDate { get; set; }
        [XmlElement(ElementName = "accountStatus")]
        public AccountStatus AccountStatus { get; set; }
        [XmlElement(ElementName = "lastChangeDate")]
        public string LastChangeDate { get; set; }
        [XmlElement(ElementName = "actualAmount")]
        public string ActualAmount { get; set; }
        [XmlElement(ElementName = "availableAmount")]
        public string AvailableAmount { get; set; }
        [XmlElement(ElementName = "besAmount")]
        public string BesAmount { get; set; }
        [XmlElement(ElementName = "bedAmount")]
        public string BedAmount { get; set; }
        [XmlElement(ElementName = "blockAmount")]
        public string BlockAmount { get; set; }
        [XmlElement(ElementName = "blockDate")]
        public string BlockDate { get; set; }
        [XmlElement(ElementName = "stampCount")]
        public string StampCount { get; set; }
        [XmlElement(ElementName = "signCount")]
        public string SignCount { get; set; }
        [XmlElement(ElementName = "signDescription")]
        public string SignDescription { get; set; }
        [XmlElement(ElementName = "accountOwnershipType")]
        public AccountOwnershipType AccountOwnershipType { get; set; }
        [XmlElement(ElementName = "createBranchCode")]
        public string CreateBranchCode { get; set; }
        [XmlElement(ElementName = "AccountHaveSupportType")]
        public AccountHaveSupportType AccountHaveSupportType { get; set; }
        [XmlElement(ElementName = "RightOfWithdrawalType")]
        public RightOfWithdrawalType RightOfWithdrawalType { get; set; }
        [XmlElement(ElementName = "trusteeBranchCode")]
        public string TrusteeBranchCode { get; set; }
        [XmlElement(ElementName = "errorMessageList")]
        public string ErrorMessageList { get; set; }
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
        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }
    }

    [XmlRoot(ElementName = "customerAccountList")]
    public class CustomerAccountList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.AccountVO")]
        public List<AccountVO> AccountVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerAccountsVO")]
    public class ResponseCoreModel
    {
        [XmlElement(ElementName = "customerAccountList")]
        public CustomerAccountList CustomerAccountList { get; set; }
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
