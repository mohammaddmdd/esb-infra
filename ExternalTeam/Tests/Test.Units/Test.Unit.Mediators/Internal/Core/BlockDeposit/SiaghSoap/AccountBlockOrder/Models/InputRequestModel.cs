
namespace Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Models
{
    public class InputRequest
    {
        public string Organization { get; set; }
        public string LetterNumber { get; set; }
        public string AccountNumber { get; set; }
        public string PersonType { get; set; }
        public string PersonCode { get; set; }
        public decimal? BlockAmount { get; set; }
        public string DueDate { get; set; }
        public bool? IsReal { get; set; }

        internal static InputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new InputRequest
            {
                Organization = inputRequest.Organization,
                LetterNumber = inputRequest.LetterNumber,
                AccountNumber = inputRequest.AccountNumber,
                PersonType = inputRequest.PersonType,
                PersonCode = inputRequest.PersonCode,
                BlockAmount = inputRequest.BlockAmount,
                DueDate = inputRequest.DueDate,
                IsReal = inputRequest.IsReal,
            };
        }
    }
}
