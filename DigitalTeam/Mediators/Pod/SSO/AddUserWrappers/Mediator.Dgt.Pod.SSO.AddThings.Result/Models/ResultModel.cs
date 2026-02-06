using Mediator.Dgt.Pod.SSO.AddThings.Result.Models.ResultModels.AddThingsResultModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.AddThings.Result.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        internal static Result Create(AddThingsResult addThingsData, string ssoId)
        {
            if (addThingsData == null)
                return null;

            return new Result
            {
                RsCode = addThingsData.RsCode,
                Message = addThingsData.Message,
                IsSuccess = addThingsData.IsSuccess,
                ResultData = ResultData.Create(ssoId)
            };
        }
    }
}