using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.Core.GetCustomerDeposits.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.SignerInfoVO")]
    public class SignerInfoVO
    {
        [XmlElement(ElementName = "portion")]
        public string Portion { get; set; }

        [XmlElement(ElementName = "customerRelationWithDepositPersian")]
        public string CustomerRelationWithDepositPersian { get; set; }

        [XmlElement(ElementName = "customerRelationWithDepositEnglish")]
        public string CustomerRelationWithDepositEnglish { get; set; }

        [XmlElement(ElementName = "fullName")]
        public string FullName { get; set; }

        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
    }

    [XmlRoot(ElementName = "signerInfo")]
    public class SignerInfo
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.SignerInfoVO")]
        public List<SignerInfoVO> SignerInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "withdrawTools")]
    public class WithdrawTools
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }

    [XmlRoot(ElementName = "withdrawToolCodes")]
    public class WithdrawToolCodes
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.InterestRateInfoDTO")]
    public class InterestRateInfoDTO
    {
        [XmlElement(ElementName = "onAccountInterestId")]
        public string OnAccountInterestId { get; set; }

        [XmlElement(ElementName = "onAccountRateInfoId")]
        public string OnAccountRateInfoId { get; set; }

        [XmlElement(ElementName = "interestName")]
        public string InterestName { get; set; }

        [XmlElement(ElementName = "rate")]
        public string Rate { get; set; }
    }

    [XmlRoot(ElementName = "depositInterestRateInfo")]
    public class DepositInterestRateInfo
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.InterestRateInfoDTO")]
        public List<InterestRateInfoDTO> InterestRateInfoDTO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO")]
    public class DepositInfoLightVO
    {
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }

        [XmlElement(ElementName = "mainCustomerNumber")]
        public string MainCustomerNumber { get; set; }

        [XmlElement(ElementName = "depositTitle")]
        public string DepositTitle { get; set; }

        [XmlElement(ElementName = "depositTypeNumber")]
        public string DepositTypeNumber { get; set; }

        [XmlElement(ElementName = "depositTypeTitle")]
        public string DepositTypeTitle { get; set; }

        [XmlElement(ElementName = "customerRelationWithDepositPersian")]
        public string CustomerRelationWithDepositPersian { get; set; }

        [XmlElement(ElementName = "customerRelationWithDepositEnglish")]
        public string CustomerRelationWithDepositEnglish { get; set; }

        [XmlElement(ElementName = "depositState")]
        public string DepositState { get; set; }

        [XmlElement(ElementName = "currencyName")]
        public string CurrencyName { get; set; }

        [XmlElement(ElementName = "currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }

        [XmlElement(ElementName = "withdrawRight")]
        public string WithdrawRight { get; set; }

        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }

        [XmlElement(ElementName = "depositIban")]
        public string DepositIban { get; set; }

        [XmlElement(ElementName = "portion")]
        public string Portion { get; set; }

        [XmlElement(ElementName = "isSpecial")]
        public string IsSpecial { get; set; }

        [XmlElement(ElementName = "fullName")]
        public string FullName { get; set; }

        [XmlElement(ElementName = "individualOrSharedDeposit")]
        public string IndividualOrSharedDeposit { get; set; }

        [XmlElement(ElementName = "openingDate")]
        public string OpeningDate { get; set; }

        [XmlElement(ElementName = "signerInfo")]
        public SignerInfo SignerInfo { get; set; }

        [XmlElement(ElementName = "isLongTerm")]
        public string IsLongTerm { get; set; }

        // New response items

        [XmlElement(ElementName = "isCommercialDeposit")]
        public string IsCommercialDeposit { get; set; }

        [XmlElement(ElementName = "withdrawTools")]
        public WithdrawTools WithdrawTools { get; set; }

        [XmlElement(ElementName = "followCode")]
        public string FollowCode { get; set; }

        [XmlElement(ElementName = "availableAmount")]
        public string AvailableAmount { get; set; }

        [XmlElement(ElementName = "actualAmount")]
        public string ActualAmount { get; set; }

        [XmlElement(ElementName = "currentWithoutChequeBook")]
        public string CurrentWithoutChequeBook { get; set; }

        [XmlElement(ElementName = "withdrawToolCodes")]
        public WithdrawToolCodes WithdrawToolCodes { get; set; }

        [XmlElement(ElementName = "depositRight")]
        public string DepositRight { get; set; }

        [XmlElement(ElementName = "englishIndividualOrSharedDeposit")]
        public string EnglishIndividualOrSharedDeposit { get; set; }

        [XmlElement(ElementName = "depositIdentity")]
        public string DepositIdentity { get; set; }

        [XmlElement(ElementName = "depositIdentityCode")]
        public string DepositIdentityCode { get; set; }

        [XmlElement(ElementName = "depositInterestRateInfo")]
        public DepositInterestRateInfo DepositInterestRateInfo { get; set; }

        [XmlElement(ElementName = "withdrawRightWithCheque")]
        public string WithdrawRightWithCheque { get; set; }

        [XmlElement(ElementName = "depositTypeTreeRoot")]
        public string DepositTypeTreeRoot { get; set; }

        [XmlElement(ElementName = "depositTypeTreeRootCode")]
        public string DepositTypeTreeRootCode { get; set; }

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

    [XmlRoot(ElementName = "depositInfoVOs")]
    public class DepositInfoVOs
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO")]
        public List<DepositInfoLightVO> DepositInfoLightVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerDepositsInfoVO")]
    public class CustomerDepositsInfoVO : GeneralVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement(ElementName = "depositInfoVOs")]
        public DepositInfoVOs DepositInfoVOs { get; set; }
    }
}
