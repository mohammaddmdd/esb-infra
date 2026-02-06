using EsbResultData = Mediator.Ex.Samat.GetTraceCD.Result.Models.SubModels.ResultData;
using Mediator.Ex.Samat.GetTraceCD.Result.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Samat.GetTraceCD.Result.Shares;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Linq;

namespace Mediator.Ex.Samat.GetTraceCD.Result.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EsbResultData ResultData { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ProviderError> ProviderErrors { get; set; }

        public static Result Create(Message message, string returnValue, List<ErrorItem> errors = null, ThirdPartyResult thirdPartyResult = null)
        {
            if (message is null)
                return null;

            return new Result()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = EsbResultData.Create(returnValue),
                ErrorList = errors,
                ProviderErrors = thirdPartyResult?.Errors?.Error != null && thirdPartyResult.Errors.Error.Any() ? thirdPartyResult.Errors.Error.Select(ProviderError.Set).ToList() : null
            };
        }
    }
}
