using Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Result.Models.AuthorizeWithSignResults;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Result.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(AuthorizeWithSignResult authorizeWithSignResult)
        {
            if (authorizeWithSignResult == null)
                return null;

            return new Result()
            {
                IsSuccess = authorizeWithSignResult.IsSuccess,
                RsCode = authorizeWithSignResult.RsCode,
                Message = authorizeWithSignResult.Message
            };
        }
    }
}