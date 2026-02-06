using System.Linq;
using System.Collections.Generic;
using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResponseModels;
using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Extentions;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResultModels
{
    public class BlockInfoSrvResult
    {
        public long? Id { get; set; }

        public CurrencySrvResult Currency { get; set; }

        public string Status { get; set; }

        public string Type { get; set; }

        public decimal? Amount { get; set; }

        public string CreationDate { get; set; }

        public UserSrvResult Issuer { get; set; }

        public string SrcWallet { get; set; }

        public GuildSrvResult SrcGuild { get; set; }

        public decimal? UnblockAmount { get; set; }

        public string Description { get; set; }

        public string UniqueId { get; set; }

        public List<UnblockInfoSrvResult> UnblockInfoSrvList { get; set; }

        public UserSrvResult BlockedUser { get; set; }

        public LetterSrvResult LetterInfo { get; set; }

        public decimal? WillBeBlockAmount { get; set; }

        public WalletSrvResult Wallet { get; set; }

        public string BlockEndDate { get; set; }

        public string CauseType { get; set; }

        public string PaymentNumber { get; set; }

        public string PaymentToolType { get; set; }

        public static BlockInfoSrvResult Set(BlockInfoSrv response)
        {
            if (response == null)
                return null;

            return new BlockInfoSrvResult
            {
                Id = response.Id,
                Currency = CurrencySrvResult.Set(response.Currency),
                Status = response.Status,
                Type = response.Type,
                Amount = response.Amount,
                CreationDate = response.CreationDate.ToSafeStringDateTimeWithoutDefault(),
                Issuer = UserSrvResult.Set(response.Issuer),
                SrcWallet = response.SrcWallet,
                SrcGuild = GuildSrvResult.Set(response.SrcGuild),
                UnblockAmount = response.UnblockAmount,
                Description = response.Description,
                UniqueId = response.UniqueId,
                UnblockInfoSrvList = response.UnblockInfoSrvList?.Select(UnblockInfoSrvResult.Set).ToList(),
                BlockedUser = UserSrvResult.Set(response.BlockedUser),
                LetterInfo = LetterSrvResult.Set(response.LetterInfo),
                WillBeBlockAmount = response.WillBeBlockAmount,
                Wallet = WalletSrvResult.Set(response.Wallet),
                BlockEndDate = response.BlockEndDate.ToSafeStringDateTimeWithoutDefault(),
                CauseType = response.CauseType,
                PaymentNumber = response.PaymentNumber,
                PaymentToolType = response.PaymentToolType
            };
        }
    }
}
