using Mediator.Ex.Safteh.FinalizePublishRequest.Calculator.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.FinalizePublishRequest.Calculator.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Set(Response response)
        {

            if (response == null)
                return null;
            return new Result
            {
                IsSuccess = response.RsCode == 1,
                Message = response.Message,
                RsCode = response.RsCode,
                ResultData = ResultData.Set(response)
            };
        }
    }
}
