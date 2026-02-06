using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.In.Core.BlockDepositWithoutAmountPhoenix.Start.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static string Create(ResponseModel responseModel)
        {
            var isSuccess = responseModel.RsCode == 1 || responseModel.RsCode == 1735;
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = responseModel.Message,
                RsCode = responseModel.RsCode,
                ErrorList = responseModel.ErrorList,
                ResultData = isSuccess ? ResultDataModel.Create(responseModel) : null 
            }.ToJson();
        }
    }
}