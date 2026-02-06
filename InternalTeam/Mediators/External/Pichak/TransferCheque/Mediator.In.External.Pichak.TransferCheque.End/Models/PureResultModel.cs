using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.External.Pichak.TransferCheque.End.Models
{
    public class PureResultModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public PureResultData ResultData { get; set; }
    }
    public class PureResultData
    {
        public string RequestTraceId { get; set; }
        public string ResultCode { get; set; }
    }
}
