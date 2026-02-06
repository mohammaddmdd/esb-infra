using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.ModernBanking.CreateUser.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultDataModel ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static string Create(Message message, ResponseModel responseModel = null, UnsuccessResponseModel errorResponseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = !string.IsNullOrEmpty(errorResponseModel?.Message) ? errorResponseModel?.Message : message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Create(responseModel)
            }.ToJson();
        }
    }
}
