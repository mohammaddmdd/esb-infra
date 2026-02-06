using Mediator.Ex.Chakad.InquiryChequeInfo.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using ResultDataSuccess = Mediator.Ex.Chakad.InquiryChequeInfo.Models.SubModels.ResultDataSuccess;
using BaseResultData = Mediator.Ex.Chakad.InquiryChequeInfo.Models.SubModels.BaseResultData;

namespace Mediator.Ex.Chakad.InquiryChequeInfo.Models
{
    public class BaseResult
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }

    public class ResultSuccess : BaseResult
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataSuccess ResultData { get; set; }

        public static ResultSuccess Create(Message message, Response response, string traceId)
        {
            if (message == null) return null;

            return new ResultSuccess
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultDataSuccess.Set(response, traceId)
            };
        }
    }

    public class ResultFailed : BaseResult
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public BaseResultData ResultData { get; set; }

        public static ResultFailed Create(Message message, string traceId, List<ErrorItem> errorList)
        {
            if (message == null) return null;

            return new ResultFailed
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = BaseResultData.Set(traceId),
                ErrorList = errorList
            };
        }
    }
}
