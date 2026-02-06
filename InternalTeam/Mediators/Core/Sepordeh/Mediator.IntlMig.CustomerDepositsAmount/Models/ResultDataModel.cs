using Newtonsoft.Json;

namespace Mediator.IntlMig.CustomerDepositsAmount.Models
{
    public class ResultDataModel
    {
        public string DepositNumber { get; set; }
        public string CurrentAmount { get; set; }
        public string CurrentWithdrawableAmount { get; set; }
        public bool? WithdrawRight { get; set; }
        public string BlockedAccountAndInterestBlockedAccountAmount { get; set; }
        public string MainAccountAmount { get; set; }
        public DepositTypeModel DepositType { get; set; }
        public CurrencyModel Currency { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string OldAccountTypeNumber { get; private set; }

        public class DepositTypeModel
        {
            public string Number { get; set; }
            public string Title { get; set; }
            public string DepositTypeKind { get; set; }
            public bool? IsSpecial { get; set; }
            public bool? WithdrawRight { get; set; }
            public bool? DepositRight { get; set; }
            public bool? CanOverWithdraw { get; set; }
            public bool? HasSupporter { get; set; }
            public bool? CanOpenDeposit { get; set; }
            public bool? IsExternal { get; set; }
            public string ParentNumber { get; set; }
        }

        public class CurrencyModel
        {
            public string CurrencyName { get; set; }
            public string CurrencyISOCode { get; set; }
            public string CurrencySwiftCode { get; set; }
        }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            CurrencyModel currencyModel = null;
            if (responseModel.TransferMoneyReturnVO?.CurrencyVO != null)
            {
                currencyModel = new CurrencyModel
                {
                    CurrencyName = responseModel.TransferMoneyReturnVO?.CurrencyVO.CurrencyName,
                    CurrencyISOCode = responseModel.TransferMoneyReturnVO?.CurrencyVO.CurrencyISOCode,
                    CurrencySwiftCode = responseModel.TransferMoneyReturnVO?.CurrencyVO.CurrencySwiftCode
                };
            }

            DepositTypeModel depositType = null;
            if (responseModel.TransferMoneyReturnVO?.DepositType != null)
            {
                string number = null;
                string title = null;
                string depositTypeKind = null;
                string parentNumber = null;

                if (!string.IsNullOrEmpty(responseModel.TransferMoneyReturnVO?.DepositType.Number))
                {
                    number = responseModel.TransferMoneyReturnVO?.DepositType.Number;
                }

                if (!string.IsNullOrEmpty(responseModel.TransferMoneyReturnVO?.DepositType.Title))
                {
                    title = responseModel.TransferMoneyReturnVO?.DepositType.Title;
                }

                if (!string.IsNullOrEmpty(responseModel.TransferMoneyReturnVO?.DepositType.DepositTypeKind))
                {
                    depositTypeKind = responseModel.TransferMoneyReturnVO?.DepositType.DepositTypeKind;
                }

                if (!string.IsNullOrEmpty(responseModel.TransferMoneyReturnVO?.DepositType.ParentNumber))
                {
                    parentNumber = responseModel.TransferMoneyReturnVO?.DepositType.ParentNumber;
                }

                depositType = new DepositTypeModel
                {
                    Number = number,
                    Title = title,
                    DepositTypeKind = depositTypeKind,
                    IsSpecial = responseModel.TransferMoneyReturnVO?.DepositType.IsSpecial,
                    WithdrawRight = responseModel.TransferMoneyReturnVO?.DepositType.WithdrawRight,
                    DepositRight = responseModel.TransferMoneyReturnVO?.DepositType.DepositRight,
                    CanOverWithdraw = responseModel.TransferMoneyReturnVO?.DepositType.CanOverWithdraw,
                    HasSupporter = responseModel.TransferMoneyReturnVO?.DepositType.HasSupporter,
                    CanOpenDeposit = responseModel.TransferMoneyReturnVO?.DepositType.CanOpenDeposit,
                    IsExternal = responseModel.TransferMoneyReturnVO?.DepositType.IsExternal,
                    ParentNumber = parentNumber
                };
            }

            string depositNumber = null;
            string currentAmount = null;
            string currentWithdrawableAmount = null;
            string blockedAccountAndInterestBlockedAccountAmount = null;
            string mainAccountAmount = null;

            if (!string.IsNullOrEmpty(responseModel.TransferMoneyReturnVO?.DepositNumber))
            {
                depositNumber = responseModel.TransferMoneyReturnVO?.DepositNumber;
            }

            if (!string.IsNullOrEmpty(responseModel.TransferMoneyReturnVO?.CurrentAmount))
            {
                currentAmount = responseModel.TransferMoneyReturnVO?.CurrentAmount;
            }

            if (!string.IsNullOrEmpty(responseModel.TransferMoneyReturnVO?.CurrentWithdrawableAmount))
            {
                currentWithdrawableAmount = responseModel.TransferMoneyReturnVO?.CurrentWithdrawableAmount;
            }

            if (!string.IsNullOrEmpty(responseModel.TransferMoneyReturnVO?.BlockedAccountAndInterestBlockedAccountAmount))
            {
                blockedAccountAndInterestBlockedAccountAmount = responseModel.TransferMoneyReturnVO?.BlockedAccountAndInterestBlockedAccountAmount;
            }

            if (!string.IsNullOrEmpty(responseModel.TransferMoneyReturnVO?.MainAccountAmount))
            {
                mainAccountAmount = responseModel.TransferMoneyReturnVO?.MainAccountAmount;
            }

            var oldAccountTypeNumber = responseModel.TransferMoneyReturnVO?.otherValues.GetValue("oldAccountTypeNumber");

            return new ResultDataModel
            {
                DepositNumber = depositNumber,
                CurrentAmount = currentAmount,
                CurrentWithdrawableAmount = currentWithdrawableAmount,
                WithdrawRight = responseModel.TransferMoneyReturnVO?.WithdrawRight,
                BlockedAccountAndInterestBlockedAccountAmount = blockedAccountAndInterestBlockedAccountAmount,
                MainAccountAmount = mainAccountAmount,
                DepositType = depositType,
                Currency = currencyModel,
                OldAccountTypeNumber = string.IsNullOrEmpty(oldAccountTypeNumber) ? null : oldAccountTypeNumber
            };
        }
    }
}