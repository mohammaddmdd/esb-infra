using Mediator.Ex.Safteh.GuaranteeFinalize.Calculator.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.Safteh.GuaranteeFinalize.Calculator.Models
{
    public class SaftehInputRequest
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

        public ResultDataModel ResultData { get; set; }
    }
}
