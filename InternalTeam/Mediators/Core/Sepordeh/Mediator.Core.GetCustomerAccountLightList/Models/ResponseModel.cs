using System.Xml.Serialization;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.CoreModels;

namespace Mediator.Core.GetCustomerAccountLightList.Models
{


    [XmlRoot(ElementName = "accountType")]
    public class AccountType
    {
        [XmlElement(ElementName = "treeRoot")]
        public string TreeRoot { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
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

    [XmlRoot(ElementName = "accountCustomerTypeVO")]
    public class AccountCustomerTypeVO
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

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.WithdrawToolsLightVO")]
    public class WithdrawToolsLight
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }

    [XmlRoot(ElementName = "withdrawToolsLightVO")]
    public class WithdrawToolsLightVO
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.WithdrawToolsLightVO")]
        public List<WithdrawToolsLight> WithdrawToolsLight { get; set; }
    }

    [XmlRoot(ElementName = "customerPortionVOList")]
    public class CustomerPortionVO
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerPortionVO")]
        public List<CustomerPortion> CustomerPortion { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerPortionVO")]
    public class CustomerPortion
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "customerTitle")]
        public string CustomerTitle { get; set; }
        [XmlElement(ElementName = "portion")]
        public string Portion { get; set; }
        [XmlElement(ElementName = "signValidationDate")]
        public string SignValidationDate { get; set; }
        [XmlElement(ElementName = "signValidationStartDate")]
        public string SignValidationStartDate { get; set; }
        [XmlElement(ElementName = "relationValidationDate")]
        public string RelationValidationDate { get; set; }
        [XmlElement(ElementName = "relationValidationStartDate")]
        public string RelationValidationStartDate { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.AccountLightVO")]
    public class AccountLightVO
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
        [XmlElement(ElementName = "availableAmountForBlock")]
        public string AvailableAmountForBlock { get; set; }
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
        [XmlElement(ElementName = "accountCustomerTypeVO")]
        public AccountCustomerTypeVO AccountCustomerTypeVO { get; set; }
        [XmlElement(ElementName = "createBranchCode")]
        public string CreateBranchCode { get; set; }
        [XmlElement(ElementName = "AccountHaveSupportType")]
        public AccountHaveSupportType AccountHaveSupportType { get; set; }
        [XmlElement(ElementName = "RightOfWithdrawalType")]
        public RightOfWithdrawalType RightOfWithdrawalType { get; set; }
        [XmlElement(ElementName = "trusteeBranchCode")]
        public string TrusteeBranchCode { get; set; }
        [XmlElement(ElementName = "isoCode")]
        public string IsoCode { get; set; }
        [XmlElement(ElementName = "withdrawToolsLightVO")]
        public WithdrawToolsLightVO WithdrawToolsLightVO { get; set; }

        [XmlElement(ElementName = "customerPortionVOList")]
        public CustomerPortionVO CustomerPortionVO { get; set; }

        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public otherValues OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }

        [XmlElement(ElementName = "accTitle")]
        public string AccTitle { get; set; }

        [XmlElement(ElementName = "createBranchName")]
        public string CreateBranchName { get; set; }

        [XmlElement(ElementName = "trusteeBranchName")]
        public string TrusteeBranchName { get; set; }

        [XmlElement(ElementName = "currencyName")]
        public string CurrencyName { get; set; }

        [XmlElement(ElementName = "isMainCustomer")]
        public bool? IsMainCustomer { get; set; }

        [XmlElement(ElementName = "followCode")]
        public string FollowCode { get; set; }

        [XmlElement(ElementName = "isCoworkerDeposit")]
        public bool IsCoworkerDeposit { get; set; }

        [XmlElement(ElementName = "canViewCoworkerDepositByCurrentUser")]
        public bool CanViewCoworkerDepositByCurrentUser { get; set; }

    }



    [XmlRoot(ElementName = "accountLightList")]
    public class AccountLightList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.AccountLightVO")]
        public List<AccountLightVO> AccountLightVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerAccountsLightVO")]
    public class CustomerAccountsLightVO
    {
        [XmlElement(ElementName = "accountLightList")]
        public AccountLightList AccountLightList { get; set; }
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