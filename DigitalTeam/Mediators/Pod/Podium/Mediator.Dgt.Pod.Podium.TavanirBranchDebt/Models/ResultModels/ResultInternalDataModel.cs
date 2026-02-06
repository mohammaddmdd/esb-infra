using Mediator.Dgt.Pod.Podium.TavanirBranchDebt.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Podium.TavanirBranchDebt.Models.ResultModels
{
    public class ResultInternalData
    {

        public long? BillIdentifier { get; set; }

        public long? PaymentIdentifier { get; set; }

        public long? TotalBillDebt { get; set; }

        public long? OtherAccountDebt { get; set; }

        public long? TotalRegisterDebt { get; set; }

        public DateTime? PaymentDeadLine { get; set; }

        public DateTime? LastReadDate { get; set; }

        //  public long? LastGrossAmt { get; set; } 

        public long? LastSaleYear { get; set; }

        public long? LastSalePeriod { get; set; }

        public static ResultInternalData Create(ResponseData data)
        {
            if (data == null)
                return null;

            return new ResultInternalData()
            {

                LastReadDate = data.LastReadDate,
                PaymentDeadLine = data.PaymentDeadLine,
                PaymentIdentifier = data.PaymentIdentifier,
                BillIdentifier = data.BillIdentifier,
                // LastGrossAmt = data.LastGrossAmt,
                LastSalePeriod = data.LastSalePrd,
                LastSaleYear = data.LastSaleYear,
                OtherAccountDebt = data.OtherAccountDebt,
                TotalBillDebt = data.TotalBillDebt,
                TotalRegisterDebt = data.TotalRegisterDebt


            };
        }

    }
}
