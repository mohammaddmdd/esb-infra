using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.Edgham.BilanAggregator.Models
{
    public class InternalRequest
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public InternalResultData ResultData { get; set; }
    }

    public class InternalResultData
    {
        public List<Bilan> Bilans { get; set; }
        public int? ErrorOccurredBank { get; set; }
        public string Uid { get; set; }
    }
}
