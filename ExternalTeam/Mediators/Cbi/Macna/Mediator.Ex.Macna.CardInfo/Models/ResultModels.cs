using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Macna.CardInfo.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Macna.CardInfo.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubModels.ResultData ResultData { get; set; }

        public List<ErrorItemWithValue> ErrorList { get; set; }

        internal static Result CreateSuccess(Message message, SuccessResult response)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = SubModels.ResultData.Create(response)
            };
        }

        internal static Result CreateUnsuccess(Message message, List<ErrorItemWithValue> errors = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ErrorList = errors != null && errors.Any() ? errors : null
            };
        }
    }
}
