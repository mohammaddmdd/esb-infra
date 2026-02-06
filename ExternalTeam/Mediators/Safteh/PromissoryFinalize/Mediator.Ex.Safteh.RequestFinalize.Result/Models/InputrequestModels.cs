using System.Collections.Generic;
using Mediator.Ex.Safteh.RequestFinalize.Result.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Safteh.RequestFinalize.Result.Models
{
    public class SaftehInputRequest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public SaftehResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }
}
