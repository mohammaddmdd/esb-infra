using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.In.Core.SepahTransferMoney.End.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UID { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static string Set(ResponseModel responseModel, long currentAmount)
        {
            var result = new ResultModel() 
            {
                IsSuccess = responseModel.IsSuccess,
                Message = responseModel.Message,
                RsCode = responseModel.RsCode
            };

            if (responseModel.IsSuccess) 
            {
                result.UID = responseModel.TransactionId;
                result.ResultData = ResultDataModel.Create(responseModel, currentAmount);
            }

            return result.ToJson();
        }
    }
}
