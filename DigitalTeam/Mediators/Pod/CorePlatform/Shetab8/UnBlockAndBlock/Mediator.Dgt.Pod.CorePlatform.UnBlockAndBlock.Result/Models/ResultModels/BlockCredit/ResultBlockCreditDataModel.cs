using Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResponseModels.BlockCredit;

namespace Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResultModels.BlockCredit
{
    public class ResultBlockCreditData
    {
        public long? Id { get; set; }

        public List<long> BusinessIds { get; set; }

        public List<long> ProductIds { get; set; }

        public List<ResultBlockCreditGuildCode> GuildCodes { get; set; }

        public string HashCode { get; set; }

        public ResultBlockCreditUser User { get; set; }

        public static ResultBlockCreditData Create(ResponseBlockCreditResult response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultBlockCreditData
            {
                Id = response.Id,
                BusinessIds = response.BusinessIds,
                ProductIds = response.ProductIds,
                GuildCodes = response.GuildCodes?.Select(ResultBlockCreditGuildCode.Create).ToList(),
                HashCode = response.HashCode,
                User = ResultBlockCreditUser.Create(response.User)
            };
        }
    }
}
