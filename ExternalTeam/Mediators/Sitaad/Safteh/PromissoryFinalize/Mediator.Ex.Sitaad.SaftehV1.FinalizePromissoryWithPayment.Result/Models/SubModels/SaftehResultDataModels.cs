namespace Mediator.Ex.Sitaad.SaftehV1.FinalizePromissoryWithPayment.Result.Models.SubModels
{
    public class SaftehResultData
    {
        public string RequestId { get; set; }

        public string PaymentId { get; set; }

        public string PromissoryId { get; set; }

        public string UnSignedPdf { get; set; }

        public string MultiSignedPdf { get; set; }
    }
}
