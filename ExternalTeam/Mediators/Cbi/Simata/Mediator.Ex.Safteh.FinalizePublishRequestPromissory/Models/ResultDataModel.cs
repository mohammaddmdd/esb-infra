namespace Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Models
{
    public class ResultData
    {
        public string PromissoryId { get; set; }
        public string MultiSignedPdf { get; set; }
        public long PaymentId { get; set; }

        internal static ResultData Create(Response response, long paymentId)
        {
            if (response == null || response.Info == null) return null;
            return new ResultData
            {
                PromissoryId = response.Info?.PromissoryId,
                MultiSignedPdf = response.Info?.MultiSignedPdf,
                PaymentId = paymentId
            };
        }
    }
}
