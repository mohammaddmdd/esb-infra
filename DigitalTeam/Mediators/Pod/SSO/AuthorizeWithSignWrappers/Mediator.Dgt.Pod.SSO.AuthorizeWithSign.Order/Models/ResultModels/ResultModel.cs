using Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Order.Models.ResultModels.HandShakeResultModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Order.Models.ResultModels
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(HandShakeResult handShakeResult)
        {
            if (handShakeResult == null)
                return null;

            return new Result()
            {
                IsSuccess = handShakeResult.IsSuccess,
                RsCode = handShakeResult.RsCode,
                Message = handShakeResult.Message
            };
        }
    }
}