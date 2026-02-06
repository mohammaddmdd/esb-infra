using Mediator.Dgt.Pod.CorePlatform.DepositPodSignList.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.DepositPodSignList.Models.ResultModels
{
    public class ResultBusinessRelationWithDeposit
    {
        public string BusinessRelationWithDepositPersian { get; set; }

        public string BusinessRelationWithDepositEnglish { get; set; }

        public static ResultBusinessRelationWithDeposit Create(ResponseBusinessRelationWithDeposit response)
        {
            if (response == null)
                return null;

            return new ResultBusinessRelationWithDeposit()
            {
               BusinessRelationWithDepositEnglish = response.BusinessRelationWithDepositEnglish,
               BusinessRelationWithDepositPersian = response.BusinessRelationWithDepositPersian
            };
        }
    }
}
