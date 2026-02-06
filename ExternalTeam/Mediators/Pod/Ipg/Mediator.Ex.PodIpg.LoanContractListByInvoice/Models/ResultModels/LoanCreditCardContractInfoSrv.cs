namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResultModels
{
    public class LoanCreditCardContractInfoSrv
    {
        public decimal? CardCommissionRate { get; set; }
        public decimal? CardSubscriptionAmount { get; set; }
        public decimal? CashCardCommission { get; set; }
        public CashCardCommissionPayerUserSrv CashCardCommissionPayer { get; set; }
        public string CashCardGroup { get; set; }
        public ContractRelatedUserUserSrv ContractRelatedUser { get; set; }

        public static LoanCreditCardContractInfoSrv Set(ResponseResultModels.LoanCreditCardContractInfoSrv loanCredit)
        {
            if (loanCredit == null)
                return null;

            return new LoanCreditCardContractInfoSrv()
            {
                CardCommissionRate = loanCredit.CardCommissionRate,
                CardSubscriptionAmount = loanCredit.CardSubscriptionAmount,
                CashCardCommission = loanCredit.CashCardCommission,
                CashCardCommissionPayer = CashCardCommissionPayerUserSrv.Set(loanCredit.CashCardCommissionPayer),
                CashCardGroup = loanCredit.CashCardGroup,
                ContractRelatedUser = ContractRelatedUserUserSrv.Set(loanCredit.ContractRelatedUser)
            };
        }
    }
}