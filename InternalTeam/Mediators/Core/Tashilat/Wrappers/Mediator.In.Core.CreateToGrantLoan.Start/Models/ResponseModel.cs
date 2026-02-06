using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.In.Core.CreateToGrantLoan.Start.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }
}
