using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Safteh.EndorsementFinalize.Calculator.Models.SubModels;

namespace Mediator.Ex.Safteh.EndorsementFinalize.Calculator.Models
{
    public class InputRequest
    {
        public string RequestId { get; set; }

        public string ClientInfo { get; set; }
    }

    public class BankSignInputRequest
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public ResultData ResultData { get; set; }
    }
}
