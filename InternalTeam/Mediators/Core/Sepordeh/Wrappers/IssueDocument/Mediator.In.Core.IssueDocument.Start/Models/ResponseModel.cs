using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.Core.IssueDocument.Start.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public PodResultData ResultData { get; set; }
    }

    public class PodResultData
    {
        public ResultSettlement Result { get; set; }
    }
    public class ResultSettlement
    {
        public string TransactionId { get; set; }
    }
}
