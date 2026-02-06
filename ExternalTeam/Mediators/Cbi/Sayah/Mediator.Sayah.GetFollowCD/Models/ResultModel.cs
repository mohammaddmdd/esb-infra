using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Sayah.GetFollowCD.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultData ResultData { get; set; }

        public static Result SetFailed(Message message, List<ErrorItem> errors)
        {
            if (message == null)
                return null;

            return new Result()
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors
            };
        }

        public static Result SetSuccess(Message message, SuccessGetFollowCDResult response)
        {
            if (message == null)
                return null;

            return new Result()
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Set(response)
            };
        }
    }

    public class ResultData
    {
        public string FollowCode { get; set; }

        public static ResultData Set(SuccessGetFollowCDResult response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                FollowCode = response.ReturnValue
            };
        }
    }
}
