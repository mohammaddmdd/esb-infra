namespace Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Models
{
    public class OutputRequest
    {
        public string Organization { get; set; }
        public string LetterNumber { get; set; }
        public string AccountNumber { get; set; }
        public string PersonType { get; set; }
        public string PersonCode { get; set; }
        public decimal? BlockAmounts { get; set; }
        public string DeadlineDate { get; set; }
        public bool? IsReal { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest
            {
                Organization = inputRequest.Organization,
                LetterNumber = inputRequest.LetterNumber,
                AccountNumber = inputRequest.AccountNumber,
                PersonType = inputRequest.PersonType,
                PersonCode = inputRequest.PersonCode,
                BlockAmounts = inputRequest.BlockAmount,
                DeadlineDate = inputRequest.DueDate,
                IsReal = inputRequest.IsReal,
            };
        }
    }
}
