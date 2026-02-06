using Mediator.Dgt.Pod.Podium.TavanirBranch.Result.Models.ResultTavanirBranchInfoModels;

namespace Mediator.Dgt.Pod.Podium.TavanirBranch.Result.Models
{
    public class ResultData
    {

        public ResultTavanirBranchInfo BranchInfo { get; set; }

        public ResultTavanirBranchDebt BranchDebt { get; set; }

        public ResultTavanirLastBillImage LastBillImage { get; set; }

        internal static ResultData Create(ResultTavanirBranchInfo branchInfo, ResultTavanirBranchDebt branchDebt, ResultTavanirLastBillImage lastBillImage)
        {

            return new ResultData
            {
                BranchDebt = branchDebt,
                BranchInfo = branchInfo,
                LastBillImage = lastBillImage
            };
        }


    }
}
