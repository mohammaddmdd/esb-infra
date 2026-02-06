using ResultData = Mediator.Ex.Sitaad.BonyadeShahid.GetIsgrInfo.SubModels.ResultData;
using Mediator.Ex.Sitaad.BonyadeShahid.GetIsgrInfo.SubModels;
using Mediator.Ex.Sitaad.BonyadeShahid.GetIsgrInfo.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.BonyadeShahid.GetIsgrInfo
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItems> ErrorList { get; set; }

        public static Result Set(Message message, IsargarResult response = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.Set(response)
            };
        }
    }
}
