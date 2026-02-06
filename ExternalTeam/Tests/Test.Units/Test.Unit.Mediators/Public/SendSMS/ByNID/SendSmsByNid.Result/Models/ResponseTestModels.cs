using System.Collections.Generic;

namespace Test.Unit.Mediators.Public.SendSMS.ByNID.SendSmsByNid.Result.Models
{
    public class BaseResponseTest
    {
        public int StatusCode { get; set; }
        public string ContentType { get; set; }
        public List<SearchCustomerReponseHeaderTest> Headers { get; set; }
    }

    public class QueueResponseTest : BaseResponseTest
    {
        public string Body { get; set; }
    }

    public class SearchCustomerFailedResponseTest : BaseResponseTest
    {
        public SearchCustomerFailedResponseBodyTest Body { get; set; }
        public static SearchCustomerFailedResponseTest Set(BaseResponseTest response, SearchCustomerFailedResponseBodyTest body)
        {
            return new SearchCustomerFailedResponseTest
            {
                StatusCode = response.StatusCode,
                ContentType = response.ContentType,
                Headers = response.Headers,
                Body = body
            };
        }
    }

    public class SearchCustomerSuccessResponseTest : BaseResponseTest
    {
        public SearchCustomerSuccessResponseBodyTest Body { get; set; }
        public static SearchCustomerFailedResponseTest Set(BaseResponseTest response, SearchCustomerFailedResponseBodyTest body)
        {
            return new SearchCustomerFailedResponseTest
            {
                StatusCode = response.StatusCode,
                ContentType = response.ContentType,
                Headers = response.Headers,
                Body = body
            };
        }
    }

    public class SearchCustomerFailedResponseBodyTest : BaseResultTest
    {
        public List<SearchCustomerFailedResultTest> ResultData { get; set; }
    }

    public class SearchCustomerSuccessResponseBodyTest : BaseResultTest
    {
        public List<SearchCustomerSuccessResultTest> ResultData { get; set; }
    }

    public class SearchCustomerReponseHeaderTest
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
