namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultGrantor
    {
        public long? Id { get; set; }
        public ResultBusiness Business { get; set; }
        public string SupplyAmountTypeCode { get; set; }
        public string SupplyAmountValue { get; set; }
        public bool? Enable { get; set; }
        public ResultGuild Guild { get; set; }
        public ResultGuild InterestGuild { get; set; }
        public ResultGuild PenaltyGuild { get; set; }
    }
}
