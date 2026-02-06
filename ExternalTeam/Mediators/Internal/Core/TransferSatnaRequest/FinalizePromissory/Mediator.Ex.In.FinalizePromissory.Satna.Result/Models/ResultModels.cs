using Mediator.Ex.In.FinalizePromissory.Satna.Result.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.In.FinalizePromissory.Satna.Result.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Set(SatnaResult satnaResult)
        {

            if (satnaResult == null)
                return null;
            return new Result
            {
                IsSuccess = satnaResult.RsCode == 1,
                Message = satnaResult.Message,
                RsCode = satnaResult.RsCode,
                ResultData = ResultData.Set(satnaResult)
            };
        }
    }
}
