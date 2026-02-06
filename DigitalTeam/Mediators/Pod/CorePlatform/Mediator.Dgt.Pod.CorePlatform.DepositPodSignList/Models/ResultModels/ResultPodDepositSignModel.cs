using Mediator.Dgt.Pod.CorePlatform.DepositPodSignList.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.DepositPodSignList.Models.ResultModels
{
    public class ResultPodDepositSign
    {

        public string CustomerNumber { get; set; }

        public string FullName { get; set; }

        public string Sign { get; set; }

        public string CustomerRelationWithDepositPersian { get; set; }

        public string CustomerRelationWithDepositEnglish { get; set; }

        public List<ResultBusinessRelationWithDeposit> BusinessRelationWithDeposits { get; set; }

        public static ResultPodDepositSign Create(ResponsePodDepositSign response)
        {
            if (response == null)
                return null;

            return new ResultPodDepositSign()
            {
                CustomerNumber = response.CustomerNumber,
                FullName = response.FullName,
                Sign = response.Sign,
                CustomerRelationWithDepositPersian = response.CustomerRelationWithDepositPersian,
                CustomerRelationWithDepositEnglish = response.CustomerRelationWithDepositEnglish,
                BusinessRelationWithDeposits = response.BusinessRelationWithDepositServerList?.Select(ResultBusinessRelationWithDeposit.Create).ToList()
            };
        }
    }
}
