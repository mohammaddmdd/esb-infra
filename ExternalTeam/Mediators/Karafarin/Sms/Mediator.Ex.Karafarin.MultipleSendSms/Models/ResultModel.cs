using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Karafarin.MultipleSendSms.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using ResultData=Mediator.Ex.Karafarin.MultipleSendSms.Models.SubModels.ResultData;

namespace Mediator.Ex.Karafarin.MultipleSendSms.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Set(Message message)
        {
            if (message == null)
                return null;

            return new Result()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode
            };
        }

    }
}
