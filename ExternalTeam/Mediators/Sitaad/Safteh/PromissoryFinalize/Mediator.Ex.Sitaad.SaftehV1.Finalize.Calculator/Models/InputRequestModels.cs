using System.Collections.Generic;
using ResultData = Mediator.Ex.Sitaad.SaftehV1.Finalize.Calculator.Models.SubModels.ResultData;

using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Sitaad.SaftehV1.Finalize.Calculator.Models
{
    public class SaftehInputRequest
    {
        public string RequestId { get; set; }

        public string ClientInfo { get; set; }

        public string PromissoryId { get; set; }

        public string TransactionId { get; set; }

        public string UnSignedPdf { get; set; }

        public long PaymentId { get; set; }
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
