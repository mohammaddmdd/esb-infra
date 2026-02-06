using Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models.ResultModels
{
    public class ResultGrantorSupplyAmount
    {
        public decimal? SupplyUsedAmount { get; set; }

        public decimal? SupplyBlockAmount { get; set; }

        public long? ContractId { get; set; }

        public decimal? SupplyTotalAmount { get; set; }

        public static ResultGrantorSupplyAmount Create(ResponseGrantorSupplyAmount data)
        {
            if (data == null)
                return null;

            return new ResultGrantorSupplyAmount()
            {
                ContractId = data.ContractId,
                SupplyBlockAmount = data.SupplyBlockAmount,
                SupplyUsedAmount = data.SupplyUsedAmount,
                SupplyTotalAmount = data.SupplyTotalAmount
            };
        }
    }
}