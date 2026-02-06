using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Result.Models.SubModels;

namespace Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Result.Models
{
    public class PromissoryPublishFinalizeInputRequest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public PromissoryPublishFinalizeResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }

    public class TransactionInputRequest
    {
        public string TransactionId { get; set; }

        public string SatnaTransactionId { get; set; }
    }
}
