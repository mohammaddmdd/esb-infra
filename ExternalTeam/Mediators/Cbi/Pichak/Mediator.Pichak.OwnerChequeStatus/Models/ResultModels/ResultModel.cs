using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Pichak.OwnerChequeStatus.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Pichak.OwnerChequeStatus.Models.ResponseModels;

namespace Mediator.Pichak.OwnerChequeStatus.Models.ResultModels
{
    public class Result : IResult
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static IResult CreateSuccessful(Message message, Response response, string requestTraceId)
        {
            if (message == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = ResultData.Set(requestTraceId, response)
            };
        }

        public static IResult CreateFailed(Message message, string requestTraceId)
        {
            if (message == null)
                return null;

            return new Result
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Set(requestTraceId)
            };
        }

        public static IResult CreateFailed(Message rootMessage, Message errorMessage, FailedValidationResponse failedValidationResponse, string requestTraceId)
        {
            if (failedValidationResponse == null)
                return null;

            var errorList = failedValidationResponse.ErrorMessage?
                     .Where(x => !x.Key.Trim().Contains(' '))
                     ?.Select(x => new ErrorItem
                     {
                         ParamName = x.Key.Split('.').Last(),
                         Code = errorMessage.RsCode,
                         ParamPath = x.Key,
                         Desc = errorMessage.FaMessage
                     })?.ToList();

            return new Result
            {
                IsSuccess = false,
                RsCode = rootMessage.RsCode,
                Message = rootMessage.FaMessage,
                ResultData = ResultData.Set(requestTraceId),
                ErrorList = errorList != null && errorList.Any() ? errorList : null
            };
        }
    }
}
