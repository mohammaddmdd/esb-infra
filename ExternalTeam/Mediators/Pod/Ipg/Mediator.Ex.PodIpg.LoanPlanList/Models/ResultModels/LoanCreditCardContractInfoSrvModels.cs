using Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models.ResultModels
{   

    public class LoanCreditCardContractInfoSrvResult
    {
        public decimal? CardCommissionRate { get; set; }

        public decimal? CardSubscriptionAmount { get; set; }

        public decimal? CashCardCommission { get; set; }

        public UserSrvResult CashCardCommissionPayer { get; set; }

        public string CashCardGroup { get; set; }

        public UserSrvResult ContractRelatedUser { get; set; }

        public static LoanCreditCardContractInfoSrvResult Set(LoanCreditCardContractInfoSrv response)
        {
            if (response == null)
                return null;

            return new LoanCreditCardContractInfoSrvResult
            {
                CardCommissionRate = response.CardCommissionRate,
                CardSubscriptionAmount = response.CardSubscriptionAmount,
                CashCardCommission = response.CashCardCommission,
                CashCardCommissionPayer = UserSrvResult.Set(response.CashCardCommissionPayer),
                CashCardGroup = response.CashCardGroup,
                ContractRelatedUser = UserSrvResult.Set(response.ContractRelatedUser)
            };
        }
    }
}
