using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Chakad.CustomerDeactivation.Result.Models.SubModels
{
    public class SearchCustomerByNumberResponse
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public ResponseResultData ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }
}
