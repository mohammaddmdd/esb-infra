using Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResponseModels.BlockCredit;
using Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResponseModels.UnBlockCredit;
using Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResultModels.BlockCredit;
using Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResultModels.UnBlockCredit;

namespace Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models
{
    public class ResultData
    {
        public ResultUnBlockCredit UnBlockResultData { get; set; }

        public ResultBlockCredit BlockResultData { get; set; }

        public static ResultData Create(ResponseUnBlockCreditData unBlockCreditData, ResponseBlockCreditData blockCreditData)
        {
            if (unBlockCreditData == null && blockCreditData == null)
            {
                return null;
            }

            return new ResultData
            {
                BlockResultData = ResultBlockCredit.Create(blockCreditData),
                UnBlockResultData = ResultUnBlockCredit.Create(unBlockCreditData)
            };
        }
    }
}
