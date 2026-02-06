using Newtonsoft.Json;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer.Models
{
    public class TestRootFailedResponse
    {
        public string ErrorCode { get; set; }
    }
    public class TestFailedResponse : TestRootFailedResponse
    {
        public string ErrorMessage { get; set; }
    }
    public class TestFailedValidationResponse : TestRootFailedResponse
    {
        public Dictionary<string, string> ErrorMessage { get; set; }
    }
}
