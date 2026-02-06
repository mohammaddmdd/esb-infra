using Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Models;

namespace Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Builders.RequestModelBuilder
{
    public class RequestModelBuilder
    {
        public int? Organization { get; set; }
        public string LetterNumber { get; set; }
        public string AccountNumber { get; set; }
        public int? PersonType { get; set; }
        public string PersonCode { get; set; }
        public decimal? BlockAmounts { get; set; }
        public string DeadlineDate { get; set; }
        public bool? IsReal { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                AccountNumber = inputRequest.AccountNumber,
                IsReal = inputRequest.IsReal,
                LetterNumber = inputRequest.LetterNumber,
                Organization = inputRequest.Organization,
                PersonCode = inputRequest.PersonCode,
                PersonType = inputRequest.PersonType,
                BlockAmounts = inputRequest.BlockAmount,
                DeadlineDate = inputRequest.DueDate,
            };
        }
    }
}
