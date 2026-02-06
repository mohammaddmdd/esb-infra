namespace Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Models
{
    public class PodInputRequest
    {
        public string Organization { get; set; }
        public string LetterNumber { get; set; }
        public string AccountNumber { get; set; }
        public string PersonType { get; set; }
        public string PersonCode { get; set; }
        public bool IsReal { get; set; }
    }
}
