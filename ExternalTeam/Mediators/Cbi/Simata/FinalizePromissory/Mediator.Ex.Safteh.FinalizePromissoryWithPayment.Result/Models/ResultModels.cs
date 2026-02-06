using Mediator.Ex.Safteh.FinalizePromissoryWithPayment.Result.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.Safteh.FinalizePromissoryWithPayment.Result.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Set(SaftehResult saftehResult, SatnaResult satnaResult = null)
        {
            if (saftehResult == null)
                return null;

            return new Result
            {
                RsCode = saftehResult.RsCode,
                Message = saftehResult.Message,
                IsSuccess = saftehResult.RsCode == 1,
                ResultData = ResultData.Set(saftehResult, satnaResult)
            };
        }
    }
}
