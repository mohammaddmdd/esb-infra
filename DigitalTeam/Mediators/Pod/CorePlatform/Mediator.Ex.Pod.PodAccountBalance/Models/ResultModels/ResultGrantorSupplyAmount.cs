using System.Collections.Generic;

namespace Mediator.Ex.Pod.PodAccountBalance.Models.ResultModels
{
    public class ResultGrantorSupplyAmount
    {
        public decimal? SupplyUsedAmount { get; set; }

        public decimal? SupplyBlockAmount { get; set; }

        public long? ContractId { get; set; }

        public decimal? SupplyTotalAmount { get; set; }

        internal static List<ResultGrantorSupplyAmount> Create(List<ResultGrantorSupplyAmount> data)
        {
            if (data == null || data.Count == 0) return null;
            List<ResultGrantorSupplyAmount> datas = new List<ResultGrantorSupplyAmount>();
            datas.AddRange(data);
            return datas;
        }
    }
}
