using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Sitaad.SaftehV1.FinalizePromissoryWithPayment.Result.Models.SubModels;
using Mediator.Ex.Sitaad.SaftehV1.FinalizePromissoryWithPayment.Result.Shared;

namespace Mediator.Ex.Sitaad.SaftehV1.FinalizePromissoryWithPayment.Result.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public IResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Set(PromissoryPublishFinalizeInputRequest saftehInputRequest, TransferSatnaRequestInputRequest satnaInputRequest, int version)
        {
            if (saftehInputRequest is null)
                return null;

            return new Result
            {
                RsCode = saftehInputRequest.RsCode,
                Message = saftehInputRequest.Message,
                IsSuccess = saftehInputRequest.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = version == (int)VersionType.V1 ? ResultDataV1.Set(saftehInputRequest, satnaInputRequest) : ResultDataV2.Set(saftehInputRequest, satnaInputRequest)
            };
        }
    }
}
