using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Net;
using System.Collections.Generic;
using Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Result.Models.SubModels;

namespace Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Result.Models
{
    public class QueueResult
    {
        public HttpStatusCode StatusCode { get; set; }
        public string ContentType { get; set; }
        public string Body { get; set; }

    }

    public class BodyResult
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public List<SearchCustomerByNumberResult> ResultData { get; set; }
        
    }

    public class SearchCustomerByNumberResult
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public SearchCustomerByNumberResultData ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }
}
