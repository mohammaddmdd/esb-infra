using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.Cms;

namespace Mediator.CIF.GetCustomerAccFilInfo
{

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardVO")]
    public class CardVO
    {
        [XmlElement(ElementName = "cardPAN")]
        public string CardPAN { get; set; }
        [XmlElement(ElementName = "state")]
        public string State { get; set; }
        [XmlElement(ElementName = "cvv2")]
        public string Cvv2 { get; set; }
        [XmlElement(ElementName = "expireDate")]
        public string ExpireDate { get; set; }
        [XmlElement(ElementName = "mainDepositNumber")]
        public string MainDepositNumber { get; set; }
        [XmlElement(ElementName = "accountType")]
        public string AccountType { get; set; }
        [XmlElement(ElementName = "hasPin3")]
        public string HasPin3 { get; set; }
        [XmlElement(ElementName = "pin2State")]
        public string Pin2State { get; set; }
        [XmlElement(ElementName = "pin1ValidationType")]
        public string Pin1ValidationType { get; set; }
        [XmlElement(ElementName = "pin2ValidationType")]
        public string Pin2ValidationType { get; set; }
        [XmlElement(ElementName = "supportQRCode")]
        public string SupportQRCode { get; set; }
        [XmlElement(ElementName = "readyToDeliver")]
        public string ReadyToDeliver { get; set; }
        [XmlElement(ElementName = "hotCardRequestSrc")]
        public string HotCardRequestSrc { get; set; }
        [XmlElement(ElementName = "subsidiaryAccountNumbers")]
        public SubsidiaryAccountNumbers SubsidiaryAccountNumbers { get; set; }
    }

    [XmlRoot(ElementName = "subsidiaryAccountNumbers")]
    public class SubsidiaryAccountNumbers
    {
        [XmlElement(ElementName = "string")]
        public string String { get; set; }
    }

    [XmlRoot(ElementName = "cards")]
    public class Cards
    {
        [XmlElement(ElementName = "com.fanap.cms.service.valueobjects.CardVO")]
        public List<CardVO> CardVO { get; set; }
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardListVO")]
    public class CardListVO : CmsBaseResponseObject
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        //[XmlElement(ElementName = "inputData")]
        //public string InputData { get; set; }
        //[XmlElement(ElementName = "coreRSCode")]
        //public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "cards")]
        public Cards Cards { get; set; }
    }
    [XmlRoot(ElementName = "accountType")]
    public class AccountType
    {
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
        [XmlElement(ElementName = "accountCustomerTypeVO")]
        public AccountCustomerTypeVO AccountCustomerTypeVO { get; set; }
        [XmlElement(ElementName = "createBranchCode")]
        public string CreateBranchCode { get; set; }
        [XmlElement(ElementName = "AccountHaveSupportType")]
        public AccountHaveSupportType AccountHaveSupportType { get; set; }
        [XmlElement(ElementName = "RightOfWithdrawalType")]
        public RightOfWithdrawalType RightOfWithdrawalType { get; set; }
        [XmlElement(ElementName = "errorMessageList")]
        public string ErrorMessageList { get; set; }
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
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }

    }
    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class otherValues
    {
        public string GetValue(string name)
        {
            return entry != null && entry.Any(b => b.@string.Length == 2 && b.@string[0] == name)
                ? entry.SingleOrDefault(b => b.@string[0] == name)?.@string[1]
                : "";
        }
        private otherValuesEntry[] entryField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("entry")]
        public otherValuesEntry[] entry
        {
            get
            {
                return this.entryField;
            }
            set
            {
                this.entryField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class otherValuesEntry
    {

        private string[] stringField;

        private object nullField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("string")]
        public string[] @string
        {
            get
            {
                return this.stringField;
            }
            set
            {
                this.stringField = value;
            }
        }

        /// <remarks/>
        public object @null
        {
            get
            {
                return this.nullField;
            }
            set
            {
                this.nullField = value;
            }
        }
    }
    [XmlRoot(ElementName = "depositType")]
    public class DepositType
    {
        [XmlElement(ElementName = "number")]
        public string Number { get; set; }
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
        [XmlElement(ElementName = "depositTypeKind")]
        public string DepositTypeKind { get; set; }
        [XmlElement(ElementName = "isSpecial")]
        public string IsSpecial { get; set; }
        [XmlElement(ElementName = "withdrawRight")]
        public string WithdrawRight { get; set; }
        [XmlElement(ElementName = "depositRight")]
        public string DepositRight { get; set; }
        [XmlElement(ElementName = "canOverWithdraw")]
        public string CanOverWithdraw { get; set; }
        [XmlElement(ElementName = "hasSupporter")]
        public string HasSupporter { get; set; }
        [XmlElement(ElementName = "canOpenDeposit")]
        public string CanOpenDeposit { get; set; }
        [XmlElement(ElementName = "isExternal")]
        public string IsExternal { get; set; }
        [XmlElement(ElementName = "parentNumber")]
        public string ParentNumber { get; set; }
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
    }

    [XmlRoot(ElementName = "currencyVO")]
    public class CurrencyVO
    {
        [XmlElement(ElementName = "currencyName")]
        public string CurrencyName { get; set; }
        [XmlElement(ElementName = "currencyISOCode")]
        public string CurrencyISOCode { get; set; }
        [XmlElement(ElementName = "currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositAmountVO")]
    public class DepositAmountVO
    {
        [XmlElement(ElementName = "currentAmount")]
        public string CurrentAmount { get; set; }
        [XmlElement(ElementName = "currentWithdrawableAmount")]
        public string CurrentWithdrawableAmount { get; set; }
        [XmlElement(ElementName = "currencyVO")]
        public CurrencyVO CurrencyVO { get; set; }
        [XmlElement(ElementName = "blockedAmount")]
        public string BlockedAmount { get; set; }
        [XmlElement(ElementName = "interestBlockedAmount")]
        public string InterestBlockedAmount { get; set; }
        [XmlElement(ElementName = "unClaimedAmount")]
        public string UnClaimedAmount { get; set; }
        [XmlElement(ElementName = "mortgagedAmount")]
        public string MortgagedAmount { get; set; }
        [XmlElement(ElementName = "stateCode")]
        public string StateCode { get; set; }
        [XmlElement(ElementName = "stateValue")]
        public string StateValue { get; set; }
    }

    [XmlRoot(ElementName = "depositAmountVOList")]
    public class DepositAmountVOList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositAmountVO")]
        public DepositAmountVO DepositAmountVO { get; set; }
    }

    [XmlRoot(ElementName = "customerRelationInfoList")]
    public class CustomerRelationInfoList
    {
        [XmlElement(ElementName = "entry")]
        public List<Entry> Entry { get; set; }
    }
    [XmlRoot(ElementName = "entry")]
    public class Entry
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }
    [XmlRoot(ElementName = "com.fanap.domain.shared.CategoryElement")]
    public class CategoryElement
    {
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "version")]
        public string Version { get; set; }
    }

    [XmlRoot(ElementName = "withdrawTools")]
    public class WithdrawTools
    {
        [XmlElement(ElementName = "com.fanap.domain.shared.CategoryElement")]
        public List<CategoryElement> CategoryElement { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.domain.shared.ConstantCategoryElement")]
    public class ConstantCategoryElement
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "version")]
        public string Version { get; set; }
    }

    [XmlRoot(ElementName = "customerNumberRelationInfoMap")]
    public class CustomerNumberRelationInfoMap
    {
        [XmlElement(ElementName = "entry")]
        public List<Entry> Entry { get; set; }
    }

    [XmlRoot(ElementName = "withdrawToolsElements")]
    public class WithdrawToolsElements
    {
        [XmlElement(ElementName = "com.fanap.domain.shared.ConstantCategoryElement")]
        public List<ConstantCategoryElement> ConstantCategoryElement { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.service.deposit.sharedObjects.SharedDeposit")]
    public class SharedDeposit
    {
        [XmlElement(ElementName = "number")]
        public string Number { get; set; }
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
        [XmlElement(ElementName = "type")]
        public string Type { get; set; }
        [XmlElement(ElementName = "openningDate")]
        public string OpenningDate { get; set; }
        [XmlElement(ElementName = "isExternalDeposit")]
        public string IsExternalDeposit { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "iban")]
        public string Iban { get; set; }
        [XmlElement(ElementName = "expirationDate")]
        public string ExpirationDate { get; set; }
    }

    [XmlRoot(ElementName = "interestDestDeposits")]
    public class InterestDestDeposits
    {
        [XmlElement(ElementName = "entry")]
        public Entry Entry { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomersDepositsVO")]
    public class CustomersDepositsVO
    {
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
        [XmlElement(ElementName = "depositTitle")]
        public string DepositTitle { get; set; }
        [XmlElement(ElementName = "depositType")]
        public DepositType DepositType { get; set; }
        [XmlElement(ElementName = "depositAmountVOList")]
        public DepositAmountVOList DepositAmountVOList { get; set; }
        [XmlElement(ElementName = "withdrawRight")]
        public string WithdrawRight { get; set; }
        [XmlElement(ElementName = "customerRelationInfoList")]
        public CustomerRelationInfoList CustomerRelationInfoList { get; set; }
        [XmlElement(ElementName = "withdrawTools")]
        public WithdrawTools WithdrawTools { get; set; }
        [XmlElement(ElementName = "customerNumberRelationInfoMap")]
        public CustomerNumberRelationInfoMap CustomerNumberRelationInfoMap { get; set; }
        [XmlElement(ElementName = "withdrawToolsElements")]
        public WithdrawToolsElements WithdrawToolsElements { get; set; }
        [XmlElement(ElementName = "interestDestDeposits")]
        public InterestDestDeposits InterestDestDeposits { get; set; }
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
    }

    [XmlRoot(ElementName = "customersDepositsVOs")]
    public class CustomersDepositsVOs
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomersDepositsVO")]
        public List<CustomersDepositsVO> CustomersDepositsVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerSetandCustomerVO")]
    public class CustomerSetandCustomerVO
    {
        [XmlElement(ElementName = "customersDepositsVOs")]
        public CustomersDepositsVOs CustomersDepositsVOs { get; set; }
        [XmlElement(ElementName = "sharedCustomers")]
        public string SharedCustomers { get; set; }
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
