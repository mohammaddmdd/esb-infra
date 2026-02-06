using Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Helper;
using Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
namespace Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models.ResultModels
{
    public class ResultBlockInfo
    {
        public long? Id { get; set; }

        public ResultCurrency Currency { get; set; }

        public string Status { get; set; }

        public string Type { get; set; }

        public decimal? Amount { get; set; }

        public string CreationDate { get; set; }

        public ResultBlockedUser Issuer { get; set; }

        public string SrcWallet { get; set; }

        public decimal? UnblockAmount { get; set; }

        public string Context { get; set; }

        public string TransactionId { get; set; }

        public List<ResultUnblockInfoList> UnblockInfoList { get; set; }

        public ResultBlockedUser BlockedUser { get; set; }

        public ResultLetterInfo LetterInfo { get; set; }

        public decimal? WillBeBlockAmount { get; set; }

        public ResultWallet Wallet { get; set; }

        public string Deadline { get; set; }

        public string CauseType { get; set; }

        public decimal? BranchCode { get; set; }

        public string CancelDate { get; set; }

        internal static ResultBlockInfo Create(ResponseBlockInfo data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultBlockInfo()
            {
                Id = data.Id,
                Currency = ResultCurrency.Create(data.Currency),
                Status = data.Status,
                Type = data.Type,
                Amount = data.Amount,
                CreationDate = data.CreationDate.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.ResultDateTimeFormat),
                Issuer = ResultBlockedUser.Create(data.Issuer),
                SrcWallet = data.SrcWallet,
                UnblockAmount = data.UnblockAmount,
                Context = data.Description,
                TransactionId = data.UniqueId,
                BlockedUser = ResultBlockedUser.Create(data.BlockedUser),
                LetterInfo = ResultLetterInfo.Create(data.LetterInfo, logger),
                WillBeBlockAmount = data.WillBeBlockAmount,
                Wallet = ResultWallet.Create(data.Wallet),
                Deadline = data.BlockEndDate.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.ResultDateTimeFormat),
                CauseType = data.CauseType,
                BranchCode = data.BranchCode,
                UnblockInfoList = ResultUnblockInfoList.Create(data.UnblockInfoSrvList, logger),
                CancelDate = data.CancelDate.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.ResultDateTimeFormat)
            };
        }
    }
}
