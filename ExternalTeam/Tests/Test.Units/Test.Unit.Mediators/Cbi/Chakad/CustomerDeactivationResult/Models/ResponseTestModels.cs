using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationResult.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationResult.Models
{
    public class ResponseTest
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItemTest> ErrorList { get; set; }
        public List<SearchCustomerByNumberResponseTest> ResultData { get; set; }
    }
}
