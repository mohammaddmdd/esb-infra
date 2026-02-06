using Mediator.Dgt.Pod.Podium.TavanirBranch.Result.Models.ResultTavanirBranchInfoModels;

namespace Mediator.Dgt.Pod.Podium.TavanirBranch.Result.Models.ResultTavanirBranchDebtModels
{
    public class ResultTavanirBranchDebtProvider
    {
        public string Date { get; set; }

        public string SessionKey { get; set; }

        public ResultTavanirBranchDebtProviderData BranchDebt { get; set; }
    }
}
