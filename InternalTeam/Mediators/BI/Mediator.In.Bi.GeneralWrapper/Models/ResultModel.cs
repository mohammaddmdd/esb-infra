using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.In.Bi.GeneralWrapper.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static string CreateSuccess(Message message, ResponseModel response = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode ==1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = new ResultDataModel
                {
                    Result = response.Report
                }
            }.ToJson();
        }
        public static string CreateFailed( string errorCode , string ErrorMessage)
        {
            return new ResultModel
            {
                IsSuccess =  false,
                RsCode = errorCode.ToSafeInt(),
                Message = ErrorMessage
            }.ToJson();
        }

    }
}
