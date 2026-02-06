using ResultData = Mediator.Ex.Topup.Ebtekar.PackageListQuery.Models.SubModels.ResultData;
using Mediator.Ex.Topup.Ebtekar.PackageListQuery.Shares;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.Topup.Ebtekar.PackageListQuery.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, Response response)
        {
            if (message == null || response == null) return null;
            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Create(response)
            };
        }
    }
}
