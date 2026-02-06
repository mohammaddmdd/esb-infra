using Mediator.Dgt.Pod.CorePlatform.CreateMultiDigitalAccount.Helpers;
using Mediator.Dgt.Pod.CorePlatform.CreateMultiDigitalAccount.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.CreateMultiDigitalAccount.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.CreateMultiDigitalAccount.Models.ResultModels
{
    public class ResultAccountInfo
    {
        public string FullName { get; set; }

        public long? UserId { get; set; }

        public string CustomerNumber { get; set; }

        public string DepositNumber { get; set; }

        public string DepositIban { get; set; }

        public string AccountTypeName { get; set; }

        public string AccountTypeCode { get; set; }

        public string AccountState { get; set; }

        public string CreationDate { get; set; }

        public string ExpireDate { get; set; }

        public string CustomerRelationWithDepositPersian { get; set; }

        public string CustomerRelationWithDepositEnglish { get; set; }

        public string IndividualOrSharedDeposit { get; set; }

        public bool? Withdrawable { get; set; }

        public bool? Depositable { get; set; }

        public decimal? Amount { get; set; }

        public ResultCurrency Currency { get; set; }

        public string CurrencySwiftCode { get; set; }

        public string Portion { get; set; }

        public string BranchCode { get; set; }

        public bool? RegisteredInSayyah { get; set; }

        public ResultUser Creator { get; set; }

        public ResultUser User { get; set; }

        public ResultTransferToUser TransferToUser { get; set; }

        public bool? LongTerm { get; set; }

        public bool? Special { get; set; }

        public static ResultAccountInfo Create(ResponseResult data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultAccountInfo()
            {
                FullName = data.FullName,
                AccountState = data.AccountState,
                AccountTypeCode = data.AccountTypeCode,
                AccountTypeName = data.AccountTypeName,
                Amount = data.Amount,
                BranchCode = data.BranchCode,
                CreationDate = data.CreationDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                Creator = ResultUser.Create(data.Creator),
                Currency = ResultCurrency.Create(data.Currency),
                CurrencySwiftCode = data.CurrencySwiftCode,
                CustomerNumber = data.CustomerNumber,
                CustomerRelationWithDepositEnglish = data.CustomerRelationWithDepositEnglish,
                CustomerRelationWithDepositPersian = data.CustomerRelationWithDepositPersian,
                Depositable = data.Depositable,
                DepositIban = data.DepositIban,
                DepositNumber = data.DepositNumber,
                ExpireDate = data.ExpireDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                IndividualOrSharedDeposit = data.IndividualOrSharedDeposit,
                LongTerm = data.LongTerm,
                Portion = data.Portion,
                RegisteredInSayyah = data.RegisteredInSayyah,
                Special = data.Special,
                TransferToUser = ResultTransferToUser.Create(data.TransferToUser, logger),
                User = ResultUser.Create(data.User),
                UserId = data.UserId,
                Withdrawable = data.Withdrawable


            };
        }
    }
}