using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.FavaCar.Domestic.RejectAdvocacyUser.V1.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result CreateSuccess(Message message, Response response)
        {
            if (message is null || response is null) return null;

            return new Result
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage                
            };
        }

        public static Result CreateUnsuccess(Message message)
        {
            if (message is null) return null;

            return new Result
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage
            };
        }
    }
}
