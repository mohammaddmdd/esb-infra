using System.Collections.Generic;

namespace Mediator.Ex.Dgt.Ahkam.SearchBlockAndUnblock.Block.Result.Models.ResultModels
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
    }
}
