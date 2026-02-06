namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultCardContractInfoSrv
    {
        public decimal? CardCommissionRate { get; set; }
        public decimal? CardSubscriptionAmount { get; set; }
        public decimal? CashCardCommission { get; set; }
        public ResultDestUser CashCardCommissionPayer { get; set; }
        public string CashCardGroup { get; set; }
        public ResultDestUser ContractRelatedUser { get; set; }
        public ResultCardGroupSrv CardGroupSrv { get; set; }
    }
}
