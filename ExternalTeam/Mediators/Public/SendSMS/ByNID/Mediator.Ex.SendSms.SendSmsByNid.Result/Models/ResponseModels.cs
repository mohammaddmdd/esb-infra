using System.Collections.Generic;

namespace Mediator.Ex.SendSms.SendSmsByNid.Result.Models
{
    public class BaseResponse
    {
        public int StatusCode { get; set; }
        public string ContentType { get; set; }
        public List<SearchCustomerReponseHeader> Headers { get; set; }
    }

    public class QueueResponse : BaseResponse
    {
        public string Body { get; set; }
    }

    public class SearchCustomerFailedResponse : BaseResponse
    {
        public SearchCustomerFailedResponseBody Body { get; set; }
        public static SearchCustomerFailedResponse Set(BaseResponse response, SearchCustomerFailedResponseBody body)
        {
            return new SearchCustomerFailedResponse
            {
                StatusCode = response.StatusCode,
                ContentType = response.ContentType,
                Headers = response.Headers,
                Body = body
            };
        }
    }

    public class SearchCustomerFailedResponseBody : BaseResult
    {
        public List<SearchCustomerFailedResult> ResultData { get; set; }
    }

    public class SearchCustomerSuccessResponseBody : BaseResult
    {
        public List<SearchCustomerSuccessResult> ResultData { get; set; }
    }

    public class SearchCustomerReponseHeader
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
