using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Dgt.Pod.CorePlatform.GetCustomerSignature.Business.Models.ResponseModels
{
    public class ResponseData
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
        public string CustomerNumber { get; set; }

        public List<ResoinseCustomerSignature> ResultData { get; set; }

    }
}
