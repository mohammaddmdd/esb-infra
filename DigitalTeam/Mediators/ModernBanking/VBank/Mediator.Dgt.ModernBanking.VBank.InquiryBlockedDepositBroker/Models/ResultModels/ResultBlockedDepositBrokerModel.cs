using Mediator.Dgt.ModernBanking.VBank.InquiryBlockedDepositBroker.Models.ResponseModels;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryBlockedDepositBroker.Models.ResultModels
{
    public class ResultBlockedDepositBroker
    {
        public long? UniqueNumber { get; set; }

        public string DepositNumber { get; set; }

        public string Iban { get; set; }

        public string NationalCode { get; set; }

        public string ActionNumber { get; set; }

        public decimal? TotalBlockAmount { get; set; }

        public decimal? TotalUnblockAmount { get; set; }

        public decimal? RemainBlockAmount { get; set; }

        public static ResultBlockedDepositBroker Create(ResponseBlockedDepositBroker data)
        {
            if (data == null)
                return null;

            return new ResultBlockedDepositBroker()
            {
                UniqueNumber = data.UniqueNumber,
                DepositNumber = data.DepositNumber,
                Iban = data.Iban,
                NationalCode = data.NationalCode,
                ActionNumber = data.ActionNumber,
                TotalBlockAmount = data.TotalBlockAmount,
                RemainBlockAmount = data.RemainBlockAmount,
                TotalUnblockAmount = data.TotalUnblockAmount
            };
        }
    }
}
