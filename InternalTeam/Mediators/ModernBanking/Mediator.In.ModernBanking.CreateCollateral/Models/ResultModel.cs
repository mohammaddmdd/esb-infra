using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.CreateCollateral.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultDataModel ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static string Create(Message message, List<ResponseModel> responseModel = null, ErrorResponseModel errorResponseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = !string.IsNullOrEmpty(errorResponseModel?.Title) ? errorResponseModel.Title : message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Create(responseModel)
            }.ToJson();
        }
    }
}
