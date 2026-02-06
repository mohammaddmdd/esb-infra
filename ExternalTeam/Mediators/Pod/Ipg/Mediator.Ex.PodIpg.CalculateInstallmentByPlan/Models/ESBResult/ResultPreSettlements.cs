namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultPreSettlements
    {
        public long? Id { get; set; }
        public long? PaidInstallmentCount { get; set; }
        public long? Amount { get; set; }
        public long? InterestAmount { get; set; }
        public long? CommissionAmount { get; set; }
        public long? PreSettlementId { get; set; }
    }
}
