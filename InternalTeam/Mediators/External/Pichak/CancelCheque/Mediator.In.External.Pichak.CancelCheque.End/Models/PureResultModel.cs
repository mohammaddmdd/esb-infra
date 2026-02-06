using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.External.Pichak.CancelCheque.End.Models
{
    public class PureResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public PureResultData ResultData { get; set; }

    }

    public class PureResultData
    {
        public string RequestTraceId { get; set; }
    }
}
