using ResultData = Mediator.Ex.EmploymentFacilities.Token.Models.SubModels.ResultData;
using Mediator.Ex.EmploymentFacilities.Token.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.EmploymentFacilities.Token.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.EmploymentFacilities.Token.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result SetRedis(Message message, string token)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.SetRedisData(token)
            };
        }

        public static Result Set(Message message, Data response = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.Create(response)
            };
        }
    }
}
