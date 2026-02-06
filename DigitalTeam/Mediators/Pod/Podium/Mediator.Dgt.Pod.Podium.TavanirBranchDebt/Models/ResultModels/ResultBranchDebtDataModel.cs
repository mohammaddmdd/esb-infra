using Mediator.Dgt.Pod.Podium.TavanirBranchDebt.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.TavanirBranchDebt.Extensions;

namespace Mediator.Dgt.Pod.Podium.TavanirBranchDebt.Models.ResultModels
{
    public class ResultBranchDebtData
    {

        public long? BillIdentifier { get; set; }

        public string EmojiCode { get; set; }

        public long? TotalRegisterDebt { get; set; }

        public long? PaymentIdentifier { get; set; }

        public long? TotalBillDebt { get; set; }

        public long? OtherAccountDebt { get; set; }

        public string PaymentDeadLine { get; set; }

        public string LastReadDate { get; set; }

        public long? LastSaleYear { get; set; }

        public long? LastSalePeriod { get; set; }

        public static ResultBranchDebtData Create(ResponseBranchDebt data)
        {
            if (data == null)
                return null;

            return new ResultBranchDebtData()
            {
                BillIdentifier = data.BillIdentifier,
                EmojiCode = data.EmojiCode,
                LastReadDate = data.LastReadDate.HasValue ? data.LastReadDate?.ToPersianDate() : null,
                LastSalePeriod = data.LastSalePrd,
                LastSaleYear = data.LastSaleYear,
                OtherAccountDebt = data.OtherAccountDebt,
                PaymentDeadLine = data.PaymentDeadLine.HasValue ? data.PaymentDeadLine?.ToPersianDate() : null,
                PaymentIdentifier = data.PaymentIdentifier,
                TotalBillDebt = data.TotalBillDebt,
                TotalRegisterDebt = data.TotalRegisterDebt,

            };
        }

    }
}
