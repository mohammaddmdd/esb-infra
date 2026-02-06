using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Harim.GenerateOtpWithTreadChat.Proxy.Result.Models.SubModels
{
    public class ResponseResultData
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }
}
