using Mediator.Ex.Chakad.ChallengeCode.Result.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.Chakad.ChallengeCode.Result.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public static Result Create(ChallengeCodeResult result)
        {
            if (result == null) return null;
            return new Result
            {
                ErrorList = result.ErrorList,
                IsSuccess = result.IsSuccess,
                Message = result.Message,
                RsCode = result.RsCode
            };
        }
    }
}
