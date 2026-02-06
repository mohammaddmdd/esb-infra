using Mediator.Dgt.Pod.SSO.EditUser.Result.Models.ResultEditUserModels;
using Mediator.Dgt.Pod.SSO.EditUser.Result.Models.ResultUsersIdentityModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.EditUser.Result.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        internal static Result Create(EditUserResult editUserData, UsersIdentityResult usersIdentityData)
        {
            if (editUserData == null)
                return null;

            return new Result
            {
                RsCode = editUserData.RsCode,
                Message = editUserData.Message,
                IsSuccess = editUserData.IsSuccess,
                ResultData = ResultData.Create(usersIdentityData?.ResultData)
            };
        }
    }
}