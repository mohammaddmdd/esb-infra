using Mediator.Dgt.Pod.Podium.TavanirBranch.Result.Models.ResultTavanirBranchInfoModels;

namespace Mediator.Dgt.Pod.Podium.TavanirBranch.Result.Models.ResultTavanirBranchDebtModels
{
    public class ResultTavanirBranchDebtProviderData
    {
        public long? BillIdentifier { get; set; }

        public string EmojiCode { get; set; } 

        public long? TotalRegisterDebt { get; set; }

        public long? PaymentIdentifier { get; set; }

        public long? TotalBillDebt { get; set; }

        public long? OtherAccountDebt { get; set; }

        public DateTime? PaymentDeadLine { get; set; }

        public DateTime? LastReadDate { get; set; }

        public long? LastSaleYear { get; set; }

        public long? LastSalePeriod { get; set; }
    }
}
