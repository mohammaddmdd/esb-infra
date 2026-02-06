using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Safteh.FinalizePublishRequest.Calculator.Models.SubModels;

namespace Mediator.Ex.Safteh.FinalizePublishRequest.Calculator.Models
{
    public class InputRequest
    {
        public string ClientInfo { get; set; }
        public long PaymentId { get; set; }
        public string RequestId { get; set; }
        public string TransactionId { get; set; }
    }
    public class BankSignInputRequest
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public BankSignResultData ResultData { get; set; }
    }
    public class Test
    {
        public string RequestId { get; set; }
        public string SignedPdf { get; set; }
        public string ClientInfo { get; set; }
        public string TransactionId { get; set; }
    }
}
