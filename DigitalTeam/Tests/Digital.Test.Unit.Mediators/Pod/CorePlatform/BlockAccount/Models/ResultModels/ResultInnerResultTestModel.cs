using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Models.ResponseModels;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Shared;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Models.ResultModels
{
    public class ResultInnerResultTest
    {
        public long? Id { get; set; }

        public ResultCurrencyTest Currency { get; set; }

        public string Status { get; set; }

        public string Type { get; set; }

        public decimal? Amount { get; set; }

        public string CreationDate { get; set; }

        public ResultIssuerTest Issuer { get; set; }

        public string SrcWallet { get; set; }

        public decimal? UnblockAmount { get; set; }

        public string Context { get; set; }

        public ResultBlockedUserTest BlockedUser { get; set; }

        public ResultLetterInfoTest LetterInfo { get; set; }

        public decimal? WillBeBlockAmount { get; set; }

        public ResultWalletTest Wallet { get; set; }

        public string Deadline { get; set; }

        public string CauseType { get; set; }

        public decimal? BranchCode { get; set; }

        public string TransactionId { get; set; }

        internal static ResultInnerResultTest Create(ResponseResultTest data)
        {
            if (data == null)
                return null;

            return new ResultInnerResultTest()
            {
                Id = data.Id,
                Currency = ResultCurrencyTest.Create(data.Currency),
                Status = data.Status,
                Type = data.Type,
                Amount = data.Amount,
                CreationDate = data.CreationDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                Issuer = ResultIssuerTest.Create(data.Issuer),
                SrcWallet = data.SrcWallet,
                UnblockAmount = data.UnblockAmount,
                Context = data.Description,
                BlockedUser = ResultBlockedUserTest.Create(data.BlockedUser),
                LetterInfo = ResultLetterInfoTest.Create(data.LetterInfo),
                WillBeBlockAmount = data.WillBeBlockAmount,
                Wallet = ResultWalletTest.Create(data.Wallet),
                Deadline = data.BlockEndDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                CauseType = data.CauseType,
                BranchCode = data.BranchCode,
                TransactionId = data.UniqueId
            };
        }
    }
}