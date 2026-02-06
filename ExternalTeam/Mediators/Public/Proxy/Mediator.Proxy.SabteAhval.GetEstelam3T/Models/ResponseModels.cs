using Mediator.Proxy.SabteAhval.GetEstelam3T.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Proxy.SabteAhval.GetEstelam3T.Models
{
    public class Response
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }
        
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }
}
