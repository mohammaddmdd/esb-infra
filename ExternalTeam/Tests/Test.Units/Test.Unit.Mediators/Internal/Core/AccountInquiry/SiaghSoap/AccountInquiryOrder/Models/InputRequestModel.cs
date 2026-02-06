namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.SiaghSoap.AccountInquiryOrder.Models
{
    public class InputRequestModel
    {
        public string Organization { get; set; }
        public string LetterNumber { get; set; }
        public string AccountNumber { get; set; }
        public string PersonType { get; set; }
        public string PersonCode { get; set; }
        public bool? IsReal { get; set; }
    }
}
