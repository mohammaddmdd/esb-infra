using System;

namespace Test.Unit.Mediators.Internal.Core.AccountUnBlock.Siagh.AccountUnBlockOrder.Models
{
    public class OutputRequest
    {
        public string Organization { get; set; }

        public string LetterNumber { get; set; }

        public string AccountNumber { get; set; }

        public string BlockLetterNumber { get; set; }

        public string PersonType { get; set; }

        public string PersonCode { get; set; }

        public bool? IsReal { get; set; }

        internal static OutputRequest CreateSuccessful(InputRequest inputRequest)
        {
            return new OutputRequest
            {
                Organization = inputRequest.Organization,
                LetterNumber = inputRequest.LetterNumber,
                AccountNumber = inputRequest.AccountNumber,
                BlockLetterNumber = inputRequest.BlockLetterNumber,
                PersonType = inputRequest.PersonType,
                PersonCode = inputRequest.PersonCode,
                IsReal = inputRequest.IsReal,
            };
        }
    }
}
