using Mediator.Dgt.PodDgt.GetCustomerAccounts.Helpers;
using Mediator.Dgt.PodDgt.GetCustomerAccounts.Models.ResponseModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodDgt.GetCustomerAccounts.Models.ResultModels
{
    public class ResultCustomerAccounts
    {
        public string DepositNumber { get; set; }

        public decimal? Amount { get; set; }

        public string CustomerNumber { get; set; }

        public string AccountTypeCode { get; set; }

        public string AccountTypeName { get; set; }

        public bool? Depositable { get; set; }

        public ResultCurrency Currency { get; set; }

        public string CurrencySwiftCode { get; set; }

        public bool? Withdrawable { get; set; }

        public string BranchCode { get; set; }

        public string DepositIban { get; set; }

        public string FullName { get; set; }

        public bool? RegisteredInSayyah { get; set; }

        public string RegisteredInSayyahDate { get; set; }

        public string CustomerRelationWithDepositPersian { get; set; }

        public string CustomerRelationWithDepositEnglish { get; set; }

        public string Portion { get; set; }

        public string IndividualOrSharedDeposit { get; set; }

        public bool? LongTerm { get; set; }

        public bool? Special { get; set; }

        public string AccountState { get; set; }

        public string OpeningDate { get; set; }

        public string ExpireDate { get; set; }

        public decimal? TotalAmount { get; set; }

        public decimal? WithdrawableAmount { get; set; }

        public long? UserId { get; set; }

        public static ResultCustomerAccounts Create(ResponseCustomerAccounts data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultCustomerAccounts()
            {
                DepositNumber = data.DepositNumber,
                Amount = data.Amount,
                CustomerNumber = data.CustomerNumber,
                AccountTypeCode = data.AccountTypeCode,
                AccountTypeName = data.AccountTypeName,
                Depositable = data.Depositable,
                CurrencySwiftCode = data.CurrencySwiftCode,
                Withdrawable = data.Withdrawable,
                BranchCode = data.BranchCode,
                DepositIban = data.DepositIban,
                FullName = data.FullName,
                RegisteredInSayyah = data.RegisteredInSayyah,
                RegisteredInSayyahDate = data.RegisteredInSayyahDate.ToSafeDateTimeWithoutDefault(logger)?.ToShamsiDateTime(logger),
                CustomerRelationWithDepositPersian = data.CustomerRelationWithDepositPersian,
                CustomerRelationWithDepositEnglish = data.CustomerRelationWithDepositEnglish,
                Portion = data.Portion,
                IndividualOrSharedDeposit = data.IndividualOrSharedDeposit,
                LongTerm = data.LongTerm,
                Special = data.Special,
                AccountState = data.AccountState,
                OpeningDate = data.CreationDate.ToSafeDateTimeWithoutDefault(logger)?.ToShamsiDateTime(logger),
                ExpireDate = data.ExpireDate.ToSafeDateTimeWithoutDefault(logger)?.ToShamsiDateTime(logger),
                Currency = ResultCurrency.Create(data.Currency),
                TotalAmount = data.TotalAmount,
                WithdrawableAmount = data.WithdrawableAmount,
                UserId = data.UserId
            };
        }
    }
}