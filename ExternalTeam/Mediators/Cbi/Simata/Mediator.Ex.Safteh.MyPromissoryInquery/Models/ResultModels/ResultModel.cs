using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Safteh.MyPromissoryInquery.Models.ResponseModels;

namespace Mediator.Ex.Safteh.MyPromissoryInquery.Models.ResultModels
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        internal static Result Set(Message message, Response response)
        {
            if (message == null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == 1 || message.RsCode == 1122,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Set(response)
            };
        }
    }
}