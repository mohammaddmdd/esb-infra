using Mediator.Dgt.PodDgt.GetBlockInfo.Helpers;
using Mediator.Dgt.PodDgt.GetBlockInfo.Models.ResponseModels;
using Mediator.Dgt.PodDgt.GetBlockInfo.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
namespace Mediator.Dgt.PodDgt.GetBlockInfo.Models.ResultModels
{
    public class ResultBlockInfo
    {
        public long? Id { get; set; }

        public ResultCurrency Currency { get; set; }

        public string Status { get; set; }

        public string Type { get; set; }

        public decimal? Amount { get; set; }

        public string CreationDate { get; set; }

        public ResultIssuer Issuer { get; set; }

        public string SrcWallet { get; set; }

        public decimal? UnblockAmount { get; set; }

        public string Context { get; set; }

        public List<ResultUnblockInfo> UnblockInfoList { get; set; }

        public ResultBlockedUser BlockedUser { get; set; }

        public ResultLetterInfo LetterInfo { get; set; }

        public string TransactionId { get; set; }

        public decimal? WillBeBlockAmount { get; set; }

        public ResultWallet Wallet { get; set; }

        public string Deadline { get; set; }

        public string CauseType { get; set; }

        public decimal? BranchCode { get; set; }
        internal static List<ResultBlockInfo> Create(List<ResponseBlockInfoSrv> data, ILogger logger)
        {
            if (data == null)
                return null;
            return data.Select(e => new ResultBlockInfo()
            {
                Id = e.Id,
                Currency = ResultCurrency.Create(e.Currency),
                Status = e.Status,
                Type = e.Type,
                Amount = e.Amount,
                CreationDate = e.CreationDate.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.ResultDateTimeFormat),
                Issuer = ResultIssuer.Create(e.Issuer),
                SrcWallet = e.SrcWallet,
                //Guild = ResultSrcGuild.Create(e.SrcGuild), Deleted By PO 
                UnblockAmount = e.UnblockAmount,
                Context = e.Description,
                UnblockInfoList = ResultUnblockInfo.Create(e.UnblockInfoSrvList, logger),
                BlockedUser = ResultBlockedUser.Create(e.BlockedUser),
                LetterInfo = ResultLetterInfo.Create(e.LetterInfo, logger),
                TransactionId = e.UniqueId,
                WillBeBlockAmount = e.WillBeBlockAmount,
                Wallet = ResultWallet.Create(e.Wallet),
                Deadline = e.BlockEndDate.ToSafeStringDateTimeWithoutDefault(logger, ConstVariables.ResultDateTimeFormat),
                CauseType = e.CauseType,
                BranchCode = e.BranchCode,
            }).ToList();
        }
    }
}