using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using Mediator.CIF.GetCustomerAccounts;

namespace Mediator.CIF.GetCustomerAccounts
{

    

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
    [XmlRoot(ElementName = "entry")]
    public class Entry
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }
    [XmlRoot(ElementName = "customerRelationInfoList")]
    public class CustomerRelationInfoList
    {
        [XmlElement(ElementName = "entry")]
        public List<Entry> Entry { get; set; }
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
    public class ComplexResult
    {
        public string Status { get; set; }
        public string FcustId { get; set; }
        public AccountVO Account { get; set; }

    }
}
