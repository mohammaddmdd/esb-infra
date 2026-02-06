using Mediator.Dgt.PodDgt.InquiryDebit.Models.ResponseModels;
namespace Mediator.Dgt.PodDgt.InquiryDebit.Models.ResultModels
{
    public class ResultInquiryDebit
    {
        public string Subscriber { get; set; }

        public string Amount { get; set; }

        public string BillId { get; set; }

        public string PayId { get; set; }

        public string Period { get; set; }

        public string RefId { get; set; }

        public static ResultInquiryDebit Set(ResponseInquiryDebitResult inquiryDebitResult)
        {
            if (inquiryDebitResult == null)
                return null;

            return new ResultInquiryDebit
            {
                Subscriber = inquiryDebitResult.Subscriber,
                Amount = inquiryDebitResult.Amount,
                BillId = inquiryDebitResult.BillId,
                PayId = inquiryDebitResult.PayId,
                Period = inquiryDebitResult.Period,
                RefId = inquiryDebitResult.RefId,
            };
        }
    }
}
