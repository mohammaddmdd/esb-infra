namespace Test.Unit.Mediators.Internal.Core.AccountInquiry.Siagh.AccountInquiryOrder.Models
{
    public class InternalInputRequest
    {
        public string Organization { get; set; }
        public string LetterNumber { get; set; }
        public string AccountNumber { get; set; }
        public string PersonType { get; set; }
        public string PersonCode { get; set; }
        public bool? IsReal { get; set; }


        internal static InternalInputRequest Create(InputRequestModel inputRequest)
        {
            if (inputRequest == null)
                return null;
            return new InternalInputRequest
            {
                AccountNumber = inputRequest.AccountNumber,
                IsReal = inputRequest.IsReal,
                LetterNumber = inputRequest.LetterNumber,
                Organization = inputRequest.Organization,
                PersonCode = inputRequest.PersonCode,
                PersonType = inputRequest.PersonType
            };
        }
    }
}
