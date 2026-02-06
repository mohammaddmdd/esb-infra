namespace Mediator.Ex.Dgt.Ahkam.AccountInquiry.Result.Models
{
    public class PodResultData
    {
        public string ReferenceNumber { get; set; }
        public int? Count { get; set; }
        public string Ott { get; set; }
        public PodResultInquiryPodDeposit Result { get; set; }
    }
}