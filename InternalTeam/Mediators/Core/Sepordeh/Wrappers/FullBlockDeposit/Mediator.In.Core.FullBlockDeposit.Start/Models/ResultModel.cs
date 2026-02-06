using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.In.Core.FullBlockDeposit.Start.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultDataModel ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static string Create(ResponseModel response)
        {
            return new ResultModel
            {
                IsSuccess = response.IsSuccess,
                Message = response.Message,
                RsCode = response.RsCode,
                ErrorList = response.ErrorList,
                ResultData = ResultDataModel.Create(response)
            }.ToJson();
        }
    }
}