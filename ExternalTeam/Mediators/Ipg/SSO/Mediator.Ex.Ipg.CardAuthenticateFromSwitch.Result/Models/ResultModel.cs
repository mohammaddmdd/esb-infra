using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Ipg.CardAuthenticateFromSwitch.Result.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static Result Set(CardAuthenticateResponse response)
        {
            if (response == null)
                return null;

            return new Result()
            {
                RsCode = response.RsCode,
                IsSuccess = response.IsSuccess,
                Message = response.Message
            };
        }
    }
}
