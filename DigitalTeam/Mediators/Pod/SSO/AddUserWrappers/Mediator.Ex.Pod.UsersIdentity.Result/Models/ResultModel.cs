using Mediator.Ex.Pod.UsersIdentity.Result.Models.ResultUsersIdentityModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.UsersIdentity.Result.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Create(UsersIdentityResult data)
        {
            if (data == null)
                return null;

            return new Result
            {
                RsCode = data.RsCode,
                Message = data.Message,
                IsSuccess = data.IsSuccess,
                ResultData = ResultData.Create(data.ResultData)
            };
        }
    }
}