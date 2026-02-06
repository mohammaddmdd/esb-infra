using Mediator.Ex.Safteh.PromissoryFinalize.Result.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.Safteh.PromissoryFinalize.Result.Models
{
    public class SaftehInputRequest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public SaftehResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }

    public class SatnaInputRequest
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public string UserReferenceNumber { get; set; }

        public string TransactionDate { get; set; }

        public string TransactionId { get; set; }

        public string TransactionCode { get; set; }
    }
}
