using Mediator.Dgt.Pod.SSO.GetPersonnelInfoWithSsoId.Result.Models.GetPersonnelInfoModels;
using Mediator.Dgt.Pod.SSO.GetPersonnelInfoWithSsoId.Result.Models.UsersIdentityModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.SSO.GetPersonnelInfoWithSsoId.Result.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        internal static Result Create(GetPersonnelInfoResult getPersonnelInfoResult, UsersIdentityResult usersIdentityResult)
        {
            if (getPersonnelInfoResult == null)
                return null;

            return new Result
            {
                RsCode = getPersonnelInfoResult.RsCode,
                Message = getPersonnelInfoResult.Message,
                IsSuccess = getPersonnelInfoResult.IsSuccess,
                ResultData = ResultData.Create(getPersonnelInfoResult.ResultData?.FirstOrDefault(), usersIdentityResult?.ResultData)
            };
        }
    }
}