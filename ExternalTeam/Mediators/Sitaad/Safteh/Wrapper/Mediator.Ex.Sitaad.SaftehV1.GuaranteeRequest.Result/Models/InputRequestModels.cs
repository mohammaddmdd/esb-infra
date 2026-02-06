using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Sitaad.SaftehV1.GuaranteeRequest.Result.Models.SubModels;

namespace Mediator.Ex.Sitaad.SaftehV1.GuaranteeRequest.Result.Models
{
    public class GuaranteeRequestInputRequest
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public GuaranteeRequestResultData ResultData { get; set; }
    }
}
