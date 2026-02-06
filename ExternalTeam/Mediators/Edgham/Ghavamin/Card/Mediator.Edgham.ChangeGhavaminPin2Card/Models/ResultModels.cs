using Mediator.Edgham.ChangeGhavaminPin2Card.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Edgham.ChangeGhavaminPin2Card.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItemWithValue> ErrorList { get; set; }
        public ResultData ResultData { get; set; }
        public static Result Set(Response response, Message message, string key, ILogger logger)
        {
            return new Result
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Set(response, key, logger)
            };
        }
    }
    public class ResultData
    {
        public string ExpireDate { get; set; }
        public string CVV2 { get; set; }
        public static ResultData Set(Response response, string key, ILogger logger)
        {
            if (response == null)
                return null;
            if (string.IsNullOrWhiteSpace(response.Cvv2) && string.IsNullOrWhiteSpace(response.ExpireDate))
                return null;

            return new ResultData
            {
                CVV2 = CommonHelper.EncryptCvv2(response.Cvv2, key, logger),
                ExpireDate = response.ExpireDate
            };
        }
    }
}
