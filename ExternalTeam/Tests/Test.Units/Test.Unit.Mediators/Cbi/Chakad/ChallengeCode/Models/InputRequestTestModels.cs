using Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Models.SubTestModels;

namespace Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Models
{
    public class InputRequestTest
    {
        public int TokenType { get; set; }

        public int RequestType { get; set; }

        public CustomerTestInput Customer { get; set; }

        public OrganizationTestInput Organization { get; set; }

        public int LegalStamp { get; set; }

        public string BankCode { get; set; }

        public string MobileNumber { get; set; }

        public string SimlessIdentifier { get; set; }

        public string RequestDateTime { get; set; }
    }
}
