using System.Linq;
using System.Collections.Generic;
using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResponseModels;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResultModels
{
    public class CreditBlockSrvResult
    {
        public long? Id { get; set; }

        public long[] BusinessIds { get; set; }

        public long[] ProductIds { get; set; }

        public List<GuildSrvResult> GuildCodes { get; set; }

        public string HashCode { get; set; }

        public UserSrvResult UserSrv { get; set; }

        public UserSrvResult Creator { get; set; }

        public long? CreatorId { get; set; }

        public decimal? UsedAmount { get; set; }

        public decimal? RemainingAmount { get; set; }

        public string CreateDate { get; set; }

        public string UnBlockDate { get; set; }

        public List<BlockInfoSrvResult> BlockInfoSrvList { get; set; }

        public string PaymentTerminalType { get; set; }

        public string Username { get; set; }

        public string MaskedCellPhoneNumber { get; set; }

        public UserSrvResult Caller { get; set; }

        public static CreditBlockSrvResult Set(CreditBlockSrv response)
        {
            if (response == null)
                return null;

            return new CreditBlockSrvResult
            {
                Id = response.Id,
                BusinessIds = response.BusinessIds,
                ProductIds = response.ProductIds,
                GuildCodes = response.GuildCodes?.Select(GuildSrvResult.Set).ToList(),
                HashCode = response.HashCode,
                UserSrv = UserSrvResult.Set(response.UserSrv),
                Creator = UserSrvResult.Set(response.Creator),
                CreatorId = response.CreatorId,
                UsedAmount = response.UsedAmount,
                RemainingAmount = response.RemainingAmount,
                CreateDate = response.CreateDate,
                UnBlockDate = response.UnBlockDate,
                BlockInfoSrvList = response.BlockInfoSrvList?.Select(BlockInfoSrvResult.Set).ToList(),
                PaymentTerminalType = response.PaymentTerminalType,
                Username = response.Username,
                MaskedCellPhoneNumber = response.MaskedCellPhoneNumber,
                Caller = UserSrvResult.Set(response.Caller)
            };
        }
    }
}
