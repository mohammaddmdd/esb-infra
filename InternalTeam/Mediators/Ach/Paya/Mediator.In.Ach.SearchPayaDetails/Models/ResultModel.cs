using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.In.Ach.SearchPayaDetails.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public List<ResultDataModel> ResultData { get; set; }

        public static string Create(ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = responseModel.RsCode == 1,
                Message = responseModel.Message,
                RsCode = responseModel.RsCode,
                ResultData = ResultDataModel.Create(responseModel)
            }.ToJson();
        }
    }
}