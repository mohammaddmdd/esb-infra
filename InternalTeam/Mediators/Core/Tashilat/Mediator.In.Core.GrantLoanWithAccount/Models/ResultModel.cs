using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.GrantLoanWithAccount.Models
{
    public interface IResponseBody { }
    public class ResultModel : IResponseBody
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public ResultDataModel ResultData { get; set; }

        public static string Create(Message message, GrantLoanFileVO grantLoanFile = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataModel.Create(grantLoanFile),
            }.ToJson();

        }
    }

}
