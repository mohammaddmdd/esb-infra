using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Harim.GenerateOtpWithTreadChat.Proxy.Result.Models.SubModels;

namespace Mediator.Harim.GenerateOtpWithTreadChat.Proxy.Result.Models
{
    public class Response
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResponseResultData[] ResultData { get; set; }

    }
}
