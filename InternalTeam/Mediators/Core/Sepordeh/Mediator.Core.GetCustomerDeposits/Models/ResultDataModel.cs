using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Core.GetCustomerDeposits.Models
{
    public class ResultDataModel
    {
        public string DepositNumber { get; set; }

        public string MainCustomerNumber { get; set; }

        public string DepositTitle { get; set; }

        public string DepositTypeNumber { get; set; }

        public string DepositTypeTitle { get; set; }

        public string CustomerRelationWithDepositPersian { get; set; }

        public string CustomerRelationWithDepositEnglish { get; set; }

        public string DepositState { get; set; }

        public string CurrencyName { get; set; }

        public string CurrencySwiftCode { get; set; }

        public string WithdrawRight { get; set; }

        public string BranchCode { get; set; }

        public string DepositIban { get; set; }

        public string Portion { get; set; }

        public string IsSpecial { get; set; }

        public string FullName { get; set; }

        public string IndividualOrSharedDeposit { get; set; }

        public string OpeningDate { get; set; }

        public bool IsLongTerm { get; set; }

        public List<SignerInfoResult> SignerInfo { get; set; }

        public bool IsCommercialDeposit { get; set; }

        public List<string> WithdrawTools { get; set; }

        public string FollowCode { get; set; }

        public string AvailableAmount { get; set; }

        public string ActualAmount { get; set; }

        public bool CurrentWithoutChequeBook { get; set; }

        public List<string> WithdrawToolCodes { get; set; }

        public bool DepositRight { get; set; }

        public string EnglishIndividualOrSharedDeposit { get; set; }

        public string DepositIdentity { get; set; }

        public string DepositIdentityCode { get; set; }

        public List<InterestRateInfo> DepositInterestRateInfo { get; set; }

        public bool WithdrawRightWithCheque { get; set; }

        public string DepositTypeTreeRoot { get; set; }

        public string DepositTypeTreeRootCode { get; set; }

        public static List<ResultDataModel> Set(List<DepositInfoLightVO> responseModel)
        {
            return responseModel?.Select(item => new ResultDataModel
            {
                DepositNumber = item.DepositNumber,
                MainCustomerNumber = item.MainCustomerNumber,
                DepositTitle = item.DepositTitle,
                DepositTypeTitle = item.DepositTypeTitle,
                DepositTypeNumber = item.DepositTypeNumber,
                CustomerRelationWithDepositPersian = item.CustomerRelationWithDepositPersian,
                CustomerRelationWithDepositEnglish = item.CustomerRelationWithDepositEnglish,
                DepositState = item.DepositState,
                CurrencyName = item.CurrencyName,
                CurrencySwiftCode = item.CurrencySwiftCode,
                WithdrawRight = item.WithdrawRight,
                DepositIban = item.DepositIban,
                Portion = item.Portion,
                IsSpecial = item.IsSpecial,
                FullName = item.FullName,
                IndividualOrSharedDeposit = item.IndividualOrSharedDeposit,
                BranchCode = item.BranchCode,
                OpeningDate = item.OpeningDate,
                IsLongTerm = string.IsNullOrEmpty(item.IsLongTerm) ? false : item.IsLongTerm.ToSafeBool(),
                SignerInfo = item?.SignerInfo?.SignerInfoVO?.Select(x => new SignerInfoResult
                {
                    CustomerNumber = x.CustomerNumber,
                    CustomerRelationWithDepositEnglish = x.CustomerRelationWithDepositEnglish,
                    CustomerRelationWithDepositPersian = x.CustomerRelationWithDepositPersian,
                    FullName = x.FullName,
                    Portion = x.Portion
                }).ToList(),
                IsCommercialDeposit = item.IsCommercialDeposit.ToSafeBool(),
                WithdrawTools = item.WithdrawTools?.String,
                FollowCode = item.FollowCode,
                AvailableAmount = item.AvailableAmount,
                ActualAmount = item.ActualAmount,
                CurrentWithoutChequeBook = item.CurrentWithoutChequeBook.ToSafeBool(),
                WithdrawToolCodes = item.WithdrawToolCodes?.String,
                DepositRight = item.DepositRight.ToSafeBool(),
                EnglishIndividualOrSharedDeposit = item.EnglishIndividualOrSharedDeposit,
                DepositIdentity = item.DepositIdentity,
                DepositIdentityCode = item.DepositIdentityCode,
                DepositInterestRateInfo = item.DepositInterestRateInfo?.InterestRateInfoDTO.Select(item => new InterestRateInfo
                {
                    OnAccountInterestId = item.OnAccountInterestId,
                    OnAccountRateInfoId = item.OnAccountRateInfoId,
                    InterestName = item.InterestName,
                    Rate = item.Rate
                }).ToList(),
                WithdrawRightWithCheque = item.WithdrawRightWithCheque.ToSafeBool(),
                DepositTypeTreeRoot = item.DepositTypeTreeRoot,
                DepositTypeTreeRootCode = item.DepositTypeTreeRootCode
            }).ToList();
        }
    }

    public class SignerInfoResult
    {
        public string CustomerNumber { get; set; }
        public string Portion { get; set; }
        public string CustomerRelationWithDepositPersian { get; set; }
        public string CustomerRelationWithDepositEnglish { get; set; }
        public string FullName { get; set; }
    }

    public class InterestRateInfo
    {
        public string OnAccountInterestId { get; set; }

        public string OnAccountRateInfoId { get; set; }

        public string InterestName { get; set; }

        public string Rate { get; set; }
    }
}
