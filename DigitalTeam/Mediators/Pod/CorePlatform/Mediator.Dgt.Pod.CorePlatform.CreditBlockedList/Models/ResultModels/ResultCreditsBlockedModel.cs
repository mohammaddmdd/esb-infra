using Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Models.ResponseModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Models.ResultModels
{
    public class ResultCreditsBlocked
    {
        public long? Id { get; set; }

        public List<long> BusinessIds { get; set; }

        public List<long> ProductIds { get; set; }

        public List<ResultGuildCode> GuildCodes { get; set; }

        public string HashCode { get; set; }

        public ResultUser User { get; set; }

        public List<ResultBlockInfo> BlockInfoList { get; set; }

        public static ResultCreditsBlocked Create(ResponseCreditsBlocked data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultCreditsBlocked()
            {
                Id = data.Id,
                BusinessIds = data.BusinessIds,
                ProductIds = data.ProductIds,
                GuildCodes = data.GuildCodes?.Select(ResultGuildCode.Create).ToList(),
                HashCode = data.HashCode,
                BlockInfoList = data.BlockInfos?.Select(x => ResultBlockInfo.Create(x, logger)).ToList(),
                User = ResultUser.Create(data.User),
            };
        }
    }
}
