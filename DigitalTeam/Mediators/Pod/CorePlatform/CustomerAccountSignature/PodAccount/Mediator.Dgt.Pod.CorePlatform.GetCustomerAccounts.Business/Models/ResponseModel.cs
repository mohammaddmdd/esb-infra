using Mediator.Dgt.Pod.CorePlatform.GetCustomerAccounts.Business.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Dgt.Pod.CorePlatform.GetCustomerAccounts.Business.Models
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
