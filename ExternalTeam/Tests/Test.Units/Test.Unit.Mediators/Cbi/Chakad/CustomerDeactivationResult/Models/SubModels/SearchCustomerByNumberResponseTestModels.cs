using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationResult.Models.SubModels
{
    public class SearchCustomerByNumberResponseTest
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public ResponseResultDataTest ResultData { get; set; }
        public List<ErrorItemTest> ErrorList { get; set; }
    }
}
