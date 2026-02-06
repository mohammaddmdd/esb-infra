using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Proxy.Models.SubModels;

namespace Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Proxy.Models
{
    public class Response
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public List<SearchCustomerByNumberResponse> ResultData { get; set; }        
    }

    public class SearchCustomerByNumberResponse
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public SearchCustomerByNumberResultDataResponse ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }
}
