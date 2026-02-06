using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Chakad.CustomerDeactivation.Proxy.Models.SubModels;

namespace Mediator.Ex.Chakad.CustomerDeactivation.Proxy.Models
{
    public class Response
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public List<SearchCustomerByNumberResponse> ResultData { get; set; }
    }    
}
