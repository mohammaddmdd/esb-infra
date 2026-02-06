using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.GetPersonnelInfoWithSsoId.Result.Models.UsersIdentityModels
{
    public class UsersIdentityResult
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public UsersIdentityResultData ResultData { get; set; }
    }
}