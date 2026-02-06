using Newtonsoft.Json;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetDepositTypeList.Models
{
    [XmlRoot(ElementName = "sendInfoToSayah")]
    public class SendInfoToSayah
    {
        [XmlElement(ElementName = "code")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Code { get; set; }
        [XmlElement(ElementName = "value")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Value { get; set; }
        [XmlElement(ElementName = "id")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }
    }

    [XmlRoot(ElementName = "interestType")]
    public class InterestType
    {
        [XmlAttribute(AttributeName = "reference")]
        public string Reference { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.OnAccountInterestDTO")]
    public class OnAccountInterestDTO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "endOfYearIntCred")]
        public string EndOfYearIntCred { get; set; }
        [XmlElement(ElementName = "interestName")]
        public string InterestName { get; set; }
        [XmlElement(ElementName = "interestSave")]
        public string InterestSave { get; set; }
        [XmlElement(ElementName = "onAccountSrcAccountType")]
        public string OnAccountSrcAccountType { get; set; }
        [XmlElement(ElementName = "recursiveInterest")]
        public string RecursiveInterest { get; set; }
        [XmlElement(ElementName = "interestType")]
        public InterestType InterestType { get; set; }
    }

    [XmlRoot(ElementName = "onAccountInterests")]
    public class OnAccountInterests
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.valueobjects.OnAccountInterestDTO")]
        public OnAccountInterestDTO OnAccountInterestDTO { get; set; }
    }

    [XmlRoot(ElementName = "currency")]
    public class Currency
    {
        [XmlElement(ElementName = "swiftCode")]
        public string SwiftCode { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.DepositTypeCurrencyInfoDTO")]
    public class DepositTypeCurrencyInfoDTO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "itemAmount")]
        public string ItemAmount { get; set; }
        [XmlElement(ElementName = "maxAmount")]
        public string MaxAmount { get; set; }
        [XmlElement(ElementName = "maxOpenningAmount")]
        public string MaxOpenningAmount { get; set; }
        [XmlElement(ElementName = "minAmount")]
        public string MinAmount { get; set; }
        [XmlElement(ElementName = "minOpenningAmount")]
        public string MinOpenningAmount { get; set; }
        [XmlElement(ElementName = "interestType")]
        public InterestType InterestType { get; set; }
        [XmlElement(ElementName = "currency")]
        public Currency Currency { get; set; }
    }

    [XmlRoot(ElementName = "depositTypeCurrencyInfos")]
    public class DepositTypeCurrencyInfos
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.valueobjects.DepositTypeCurrencyInfoDTO")]

        public List<DepositTypeCurrencyInfoDTO> DepositTypeCurrencyInfoDTO { get; set; }
    }

    [XmlRoot(ElementName = "treeRoot")]
    public class TreeRoot
    {
        [XmlElement(ElementName = "code")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Code { get; set; }
        [XmlElement(ElementName = "value")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Value { get; set; }
        [XmlElement(ElementName = "id")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }
    }

    [XmlRoot(ElementName = "depositOwnerType")]
    public class DepositOwnerType
    {
        [XmlElement(ElementName = "code")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Code { get; set; }
        [XmlElement(ElementName = "value")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Value { get; set; }
        [XmlElement(ElementName = "id")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }
    }

    [XmlRoot(ElementName = "defaultCurrency")]
    public class DefaultCurrency
    {
        [XmlElement(ElementName = "swiftCode")]
        public string SwiftCode { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
    }

    [XmlRoot(ElementName = "transferrableDepositType")]
    public class TransferrableDepositType
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "automaticExtension")]
        public string AutomaticExtension { get; set; }
        [XmlElement(ElementName = "bankClaims")]
        public string BankClaims { get; set; }
        [XmlElement(ElementName = "blockedAccountType")]
        public string BlockedAccountType { get; set; }
        [XmlElement(ElementName = "canBeSupporter")]
        public string CanBeSupporter { get; set; }
        [XmlElement(ElementName = "canOpenDeposit")]
        public string CanOpenDeposit { get; set; }
        [XmlElement(ElementName = "canOverWithdraw")]
        public string CanOverWithdraw { get; set; }
        [XmlElement(ElementName = "canSeenFromModernService")]
        public string CanSeenFromModernService { get; set; }
        [XmlElement(ElementName = "closedDepositIntDiff")]
        public string ClosedDepositIntDiff { get; set; }
        [XmlElement(ElementName = "depositRight")]
        public string DepositRight { get; set; }
        [XmlElement(ElementName = "hasIntroducer")]
        public string HasIntroducer { get; set; }
        [XmlElement(ElementName = "hasOppositeTopics")]
        public string HasOppositeTopics { get; set; }
        [XmlElement(ElementName = "hasSupporter")]
        public string HasSupporter { get; set; }
        [XmlElement(ElementName = "intDiffCharge")]
        public string IntDiffCharge { get; set; }
        [XmlElement(ElementName = "intDiffLocation")]
        public string IntDiffLocation { get; set; }
        [XmlElement(ElementName = "intDiffSave")]
        public string IntDiffSave { get; set; }
        [XmlElement(ElementName = "interestBlockAccountType")]
        public string InterestBlockAccountType { get; set; }
        [XmlElement(ElementName = "isExternal")]
        public string IsExternal { get; set; }
        [XmlElement(ElementName = "isSpecial")]
        public string IsSpecial { get; set; }
        [XmlElement(ElementName = "isStored")]
        public string IsStored { get; set; }
        [XmlElement(ElementName = "issueDepositPaper")]
        public string IssueDepositPaper { get; set; }
        [XmlElement(ElementName = "issuePassBook")]
        public string IssuePassBook { get; set; }
        [XmlElement(ElementName = "mainAccountType")]
        public string MainAccountType { get; set; }
        [XmlElement(ElementName = "number")]
        public string Number { get; set; }
        [XmlElement(ElementName = "onePerBank")]
        public string OnePerBank { get; set; }
        [XmlElement(ElementName = "onePerBranch")]
        public string OnePerBranch { get; set; }
        [XmlElement(ElementName = "sendInfoToSayah")]
        public SendInfoToSayah SendInfoToSayah { get; set; }
        [XmlElement(ElementName = "underLineCreditor")]
        public string UnderLineCreditor { get; set; }
        [XmlElement(ElementName = "underLineDebtor")]
        public string UnderLineDebtor { get; set; }
        [XmlElement(ElementName = "withdrawRight")]
        public string WithdrawRight { get; set; }
        [XmlElement(ElementName = "depositTypeCurrencyInfos")]
        public List<DepositTypeCurrencyInfos> DepositTypeCurrencyInfos { get; set; }
        [XmlElement(ElementName = "hasVirtualCard")]
        public string HasVirtualCard { get; set; }
        [XmlElement(ElementName = "parent")]
        public DepositTypeDTO Parent { get; set; }
        [XmlElement(ElementName = "treeRoot")]
        public TreeRoot TreeRoot { get; set; }
        [XmlElement(ElementName = "depositOwnerType")]
        public DepositOwnerType DepositOwnerType { get; set; }
        [XmlElement(ElementName = "unClaimedAccountType")]
        public string UnClaimedAccountType { get; set; }
        [XmlElement(ElementName = "hasPersonnelSignature")]
        public string HasPersonnelSignature { get; set; }
        [XmlElement(ElementName = "oldNumber")]
        public string OldNumber { get; set; }
        [XmlElement(ElementName = "manualInterestPayment")]
        public string ManualInterestPayment { get; set; }
        [XmlElement(ElementName = "checkSurplusAccount")]
        public string CheckSurplusAccount { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "serial")]
        public string Serial { get; set; }
        [XmlElement(ElementName = "stampCancelCharge")]
        public string StampCancelCharge { get; set; }
        [XmlElement(ElementName = "defaultCurrency")]
        public DefaultCurrency DefaultCurrency { get; set; }
        [XmlElement(ElementName = "deceasedAndIncapableAccountType")]
        public string DeceasedAndIncapableAccountType { get; set; }
        [XmlElement(ElementName = "unCertainAccountType")]
        public string UnCertainAccountType { get; set; }
        [XmlElement(ElementName = "withdrawTools")]
        public WithdrawTools WithdrawTools { get; set; }
        public string IsGovernmental { get; set; }
        [XmlElement(ElementName = "validityPeriod")]
        public string ValidityPeriod { get; set; }
        [XmlElement(ElementName = "canInstantiate")]
        public string CanInstantiate { get; set; }
        [XmlElement(ElementName = "defineDate")]
        public string DefineDate { get; set; }
        [XmlElement(ElementName = "hasInterest")]
        public string HasInterest { get; set; }
        [XmlElement(ElementName = "hasReward")]
        public string HasReward { get; set; }
        [XmlElement(ElementName = "englishName")]
        public string EnglishName { get; set; }
        [XmlElement(ElementName = "extensibleDepositType")]
        public DepositTypeDTO ExtensibleDepositType { get; set; }
        [XmlElement(ElementName = "updateDate")]
        public string UpdateDate { get; set; }
        [XmlElement(ElementName = "creditLimit")]
        public string CreditLimit { get; set; }
        [XmlElement(ElementName = "shababCode")]
        public string ShababCode { get; set; }
        [XmlElement(ElementName = "hasBorrowsBox")]
        public string HasBorrowsBox { get; set; }
    }

    [XmlRoot(ElementName = "depositType")]
    public class DepositType
    {
        [XmlAttribute(AttributeName = "reference")]
        public string Reference { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "automaticExtension")]
        public string AutomaticExtension { get; set; }
        [XmlElement(ElementName = "bankClaims")]
        public string BankClaims { get; set; }
        [XmlElement(ElementName = "blockedAccountType")]
        public string BlockedAccountType { get; set; }
        [XmlElement(ElementName = "canBeSupporter")]
        public string CanBeSupporter { get; set; }
        [XmlElement(ElementName = "canOpenDeposit")]
        public string CanOpenDeposit { get; set; }
        [XmlElement(ElementName = "canOverWithdraw")]
        public string CanOverWithdraw { get; set; }
        [XmlElement(ElementName = "canSeenFromModernService")]
        public string CanSeenFromModernService { get; set; }
        [XmlElement(ElementName = "closedDepositIntDiff")]
        public string ClosedDepositIntDiff { get; set; }
        [XmlElement(ElementName = "depositRight")]
        public string DepositRight { get; set; }
        [XmlElement(ElementName = "hasIntroducer")]
        public string HasIntroducer { get; set; }
        [XmlElement(ElementName = "hasOppositeTopics")]
        public string HasOppositeTopics { get; set; }
        [XmlElement(ElementName = "hasSupporter")]
        public string HasSupporter { get; set; }
        [XmlElement(ElementName = "intDiffCharge")]
        public string IntDiffCharge { get; set; }
        [XmlElement(ElementName = "intDiffLocation")]
        public string IntDiffLocation { get; set; }
        [XmlElement(ElementName = "intDiffSave")]
        public string IntDiffSave { get; set; }
        [XmlElement(ElementName = "interestBlockAccountType")]
        public string InterestBlockAccountType { get; set; }
        [XmlElement(ElementName = "isExternal")]
        public string IsExternal { get; set; }
        [XmlElement(ElementName = "isSpecial")]
        public string IsSpecial { get; set; }
        [XmlElement(ElementName = "isStored")]
        public string IsStored { get; set; }
        [XmlElement(ElementName = "issueDepositPaper")]
        public string IssueDepositPaper { get; set; }
        [XmlElement(ElementName = "issuePassBook")]
        public string IssuePassBook { get; set; }
        [XmlElement(ElementName = "mainAccountType")]
        public string MainAccountType { get; set; }
        [XmlElement(ElementName = "number")]
        public string Number { get; set; }
        [XmlElement(ElementName = "onePerBank")]
        public string OnePerBank { get; set; }
        [XmlElement(ElementName = "onePerBranch")]
        public string OnePerBranch { get; set; }
        [XmlElement(ElementName = "sendInfoToSayah")]
        public SendInfoToSayah SendInfoToSayah { get; set; }
        [XmlElement(ElementName = "underLineCreditor")]
        public string UnderLineCreditor { get; set; }
        [XmlElement(ElementName = "underLineDebtor")]
        public string UnderLineDebtor { get; set; }
        [XmlElement(ElementName = "withdrawRight")]
        public string WithdrawRight { get; set; }
        [XmlElement(ElementName = "depositTypeCurrencyInfos")]
        public List<DepositTypeCurrencyInfos> DepositTypeCurrencyInfos { get; set; }
        [XmlElement(ElementName = "transformationList")]
        public List<TransformationList> TransformationList { get; set; }
        [XmlElement(ElementName = "withdrawTools")]
        public WithdrawTools WithdrawTools { get; set; }
        [XmlElement(ElementName = "hasVirtualCard")]
        public string HasVirtualCard { get; set; }
        [XmlElement(ElementName = "treeRoot")]
        public TreeRoot TreeRoot { get; set; }
        [XmlElement(ElementName = "depositOwnerType")]
        public DepositOwnerType DepositOwnerType { get; set; }
        [XmlElement(ElementName = "extensibleDepositType")]
        public DepositTypeDTO ExtensibleDepositType { get; set; }
        [XmlElement(ElementName = "unClaimedAccountType")]
        public string UnClaimedAccountType { get; set; }
        [XmlElement(ElementName = "hasPersonnelSignature")]
        public string HasPersonnelSignature { get; set; }
        [XmlElement(ElementName = "creditLimit")]
        public string CreditLimit { get; set; }
        [XmlElement(ElementName = "shababCode")]
        public string ShababCode { get; set; }
        [XmlElement(ElementName = "hasBorrowsBox")]
        public string HasBorrowsBox { get; set; }
        [XmlElement(ElementName = "oldNumber")]
        public string OldNumber { get; set; }
        [XmlElement(ElementName = "manualInterestPayment")]
        public string ManualInterestPayment { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "serial")]
        public string Serial { get; set; }
        [XmlElement(ElementName = "validityPeriod")]
        public string ValidityPeriod { get; set; }
        [XmlElement(ElementName = "defaultCurrency")]
        public DefaultCurrency DefaultCurrency { get; set; }
        [XmlElement(ElementName = "deceasedAndIncapableAccountType")]
        public string DeceasedAndIncapableAccountType { get; set; }
        [XmlElement(ElementName = "unCertainAccountType")]
        public string UnCertainAccountType { get; set; }
        [XmlElement(ElementName = "isGovernmental")]
        public string IsGovernmental { get; set; }
        [XmlElement(ElementName = "checkSurplusAccount")]
        public string CheckSurplusAccount { get; set; }
        [XmlElement(ElementName = "canInstantiate")]
        public string CanInstantiate { get; set; }
        [XmlElement(ElementName = "defineDate")]
        public string DefineDate { get; set; }
        [XmlElement(ElementName = "hasInterest")]
        public string HasInterest { get; set; }
        [XmlElement(ElementName = "hasReward")]
        public string HasReward { get; set; }
        [XmlElement(ElementName = "englishName")]
        public string EnglishName { get; set; }
        [XmlElement(ElementName = "stampCancelCharge")]
        public string StampCancelCharge { get; set; }
        [XmlElement(ElementName = "updateDate")]
        public string UpdateDate { get; set; }
        [XmlElement(ElementName = "parent")]
        public DepositTypeDTO Parent { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.DepositTypeTransformationInfoDTO")]
    public class DepositTypeTransformationInfoDTO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "from")]
        public string From { get; set; }
        [XmlElement(ElementName = "to")]
        public string To { get; set; }
        [XmlElement(ElementName = "transferrableDepositType")]
        public DepositTypeDTO TransferrableDepositType { get; set; }
        [XmlElement(ElementName = "depositType")]
        public DepositTypeDTO DepositType { get; set; }
    }

    [XmlRoot(ElementName = "transformationList")]
    public class TransformationList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.valueobjects.DepositTypeTransformationInfoDTO")]
        public List<DepositTypeTransformationInfoDTO> DepositTypeTransformationInfoDTO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.service.shared.serviceobjects.CategoryElementVO")]
    public class CategoryElementVO
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
    }

   [XmlRoot(ElementName = "withdrawTools")]
    public class WithdrawTools
    {
        [XmlElement(ElementName = "com.fanap.service.shared.serviceobjects.CategoryElementVO")]
        public List<CategoryElementVO> CategoryElementVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.DepositTypeDTO")]
    public class DepositTypeDTO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "automaticExtension")]
        public string AutomaticExtension { get; set; }
        [XmlElement(ElementName = "bankClaims")]
        public string BankClaims { get; set; }
        [XmlElement(ElementName = "blockedAccountType")]
        public string BlockedAccountType { get; set; }
        [XmlElement(ElementName = "canBeSupporter")]
        public string CanBeSupporter { get; set; }
        [XmlElement(ElementName = "canOpenDeposit")]
        public string CanOpenDeposit { get; set; }
        [XmlElement(ElementName = "canOverWithdraw")]
        public string CanOverWithdraw { get; set; }
        [XmlElement(ElementName = "canSeenFromModernService")]
        public string CanSeenFromModernService { get; set; }
        [XmlElement(ElementName = "closedDepositIntDiff")]
        public string ClosedDepositIntDiff { get; set; }
        [XmlElement(ElementName = "depositRight")]
        public string DepositRight { get; set; }
        [XmlElement(ElementName = "hasIntroducer")]
        public string HasIntroducer { get; set; }
        [XmlElement(ElementName = "hasOppositeTopics")]
        public string HasOppositeTopics { get; set; }
        [XmlElement(ElementName = "hasSupporter")]
        public string HasSupporter { get; set; }
        [XmlElement(ElementName = "intDiffCharge")]
        public string IntDiffCharge { get; set; }
        [XmlElement(ElementName = "intDiffLocation")]
        public string IntDiffLocation { get; set; }
        [XmlElement(ElementName = "intDiffSave")]
        public string IntDiffSave { get; set; }
        [XmlElement(ElementName = "interestBlockAccountType")]
        public string InterestBlockAccountType { get; set; }
        [XmlElement(ElementName = "isExternal")]
        public string IsExternal { get; set; }
        [XmlElement(ElementName = "isSpecial")]
        public string IsSpecial { get; set; }
        [XmlElement(ElementName = "isStored")]
        public string IsStored { get; set; }
        [XmlElement(ElementName = "issueDepositPaper")]
        public string IssueDepositPaper { get; set; }
        [XmlElement(ElementName = "issuePassBook")]
        public string IssuePassBook { get; set; }
        [XmlElement(ElementName = "mainAccountType")]
        public string MainAccountType { get; set; }
        [XmlElement(ElementName = "number")]
        public string Number { get; set; }
        [XmlElement(ElementName = "onePerBank")]
        public string OnePerBank { get; set; }
        [XmlElement(ElementName = "onePerBranch")]
        public string OnePerBranch { get; set; }
        [XmlElement(ElementName = "sendInfoToSayah")]
        public SendInfoToSayah SendInfoToSayah { get; set; }
        [XmlElement(ElementName = "underLineCreditor")]
        public string UnderLineCreditor { get; set; }
        [XmlElement(ElementName = "underLineDebtor")]
        public string UnderLineDebtor { get; set; }
        [XmlElement(ElementName = "withdrawRight")]
        public string WithdrawRight { get; set; }
        [XmlElement(ElementName = "depositTypeCurrencyInfos")]
        public DepositTypeCurrencyInfos DepositTypeCurrencyInfos { get; set; }
        [XmlElement(ElementName = "transformationList")]
        public TransformationList TransformationList { get; set; }
        [XmlElement(ElementName = "withdrawTools")]
        public WithdrawTools WithdrawTools { get; set; }
        [XmlElement(ElementName = "hasVirtualCard")]
        public string HasVirtualCard { get; set; }
        [XmlElement(ElementName = "treeRoot")]
        public TreeRoot TreeRoot { get; set; }
        [XmlElement(ElementName = "depositOwnerType")]
        public DepositOwnerType DepositOwnerType { get; set; }
        [XmlElement(ElementName = "extensibleDepositType")]
        public DepositTypeDTO ExtensibleDepositType { get; set; }
        [XmlElement(ElementName = "unClaimedAccountType")]
        public string UnClaimedAccountType { get; set; }
        [XmlElement(ElementName = "hasPersonnelSignature")]
        public string HasPersonnelSignature { get; set; }
        [XmlElement(ElementName = "creditLimit")]
        public string CreditLimit { get; set; }
        [XmlElement(ElementName = "shababCode")]
        public string ShababCode { get; set; }
        [XmlElement(ElementName = "hasBorrowsBox")]
        public string HasBorrowsBox { get; set; }
        [XmlElement(ElementName = "oldNumber")]
        public string OldNumber { get; set; }
        [XmlElement(ElementName = "manualInterestPayment")]
        public string ManualInterestPayment { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "serial")]
        public string Serial { get; set; }
        [XmlElement(ElementName = "validityPeriod")]
        public string ValidityPeriod { get; set; }
        [XmlElement(ElementName = "defaultCurrency")]
        public DefaultCurrency DefaultCurrency { get; set; }
        [XmlElement(ElementName = "deceasedAndIncapableAccountType")]
        public string DeceasedAndIncapableAccountType { get; set; }
        [XmlElement(ElementName = "unCertainAccountType")]
        public string UnCertainAccountType { get; set; }
        [XmlElement(ElementName = "isGovernmental")]
        public string IsGovernmental { get; set; }
        [XmlElement(ElementName = "checkSurplusAccount")]
        public string CheckSurplusAccount { get; set; }
        [XmlElement(ElementName = "canInstantiate")]
        public string CanInstantiate { get; set; }
        [XmlElement(ElementName = "defineDate")]
        public string DefineDate { get; set; }
        [XmlElement(ElementName = "hasInterest")]
        public string HasInterest { get; set; }
        [XmlElement(ElementName = "hasReward")]
        public string HasReward { get; set; }
        [XmlElement(ElementName = "englishName")]
        public string EnglishName { get; set; }
        [XmlElement(ElementName = "stampCancelCharge")]
        public string StampCancelCharge { get; set; }
        [XmlElement(ElementName = "updateDate")]
        public string UpdateDate { get; set; }
        [XmlElement(ElementName = "parent")]
        public DepositTypeDTO Parent { get; set; }
    }

    [XmlRoot(ElementName = "depositTypeList")]
    public class DepositTypeList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.valueobjects.DepositTypeDTO")]
        public List<DepositTypeDTO> DepositTypeDTO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositTypeInfo")]
    public class DepositTypeInfo
    {
        [XmlElement(ElementName = "depositTypeList")]
        public DepositTypeList DepositTypeList { get; set; }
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

