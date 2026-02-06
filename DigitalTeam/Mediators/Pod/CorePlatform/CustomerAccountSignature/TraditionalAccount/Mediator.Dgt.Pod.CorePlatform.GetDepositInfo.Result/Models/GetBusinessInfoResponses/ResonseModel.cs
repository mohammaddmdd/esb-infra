using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Dgt.Pod.CorePlatform.GetDepositInfo.Result.Models.GetBusinessInfoResponses
{
    public class Response
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public ResponseData ResultData { get; set; }
    }
}
