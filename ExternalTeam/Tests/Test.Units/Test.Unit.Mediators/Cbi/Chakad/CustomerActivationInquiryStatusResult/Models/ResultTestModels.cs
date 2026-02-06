
using System.Net;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusResult.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusResult.Models
{

    public class QueueResultTest
    {
        public HttpStatusCode StatusCode { get; set; }
        public string ContentType { get; set; }
        public string Body { get; set; }

    }

    public class BodyResultTest
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItemTest> ErrorList { get; set; }
        public List<SearchCustomerByNumberResultTest> ResultData { get; set; }
    }

    public class SearchCustomerByNumberResultTest
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public SearchCustomerByNumberResultDataTest ResultData { get; set; }
        public List<ErrorItemTest> ErrorList { get; set; }
    }
}
