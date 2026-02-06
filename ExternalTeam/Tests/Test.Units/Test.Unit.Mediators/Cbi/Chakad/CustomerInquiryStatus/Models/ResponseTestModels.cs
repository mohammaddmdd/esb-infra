using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Chakad.CustomerInquiryStatus.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerInquiryStatus.Models
{
    public class ResponseTest
    {
        public List<ActivationStatusResponseTest> ActivationStatus { get; set; }
    }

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
