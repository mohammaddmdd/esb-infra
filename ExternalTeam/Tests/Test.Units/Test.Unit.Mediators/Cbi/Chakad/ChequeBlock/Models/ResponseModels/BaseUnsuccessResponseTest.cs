using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.ResponseModels.Models.ResponseModels
{
    public class BaseUnsuccessResponseTest
    {
        public string ErrorCode { get; set; }
    }

    public class UnsuccessResponseTest : BaseUnsuccessResponseTest
    {
        public string ErrorMessage { get; set; }
    }
    public class UnsuccessValidationResponseTest : BaseUnsuccessResponseTest
    {
        public Dictionary<string, string> ErrorMessage { get; set; }
    }
}
