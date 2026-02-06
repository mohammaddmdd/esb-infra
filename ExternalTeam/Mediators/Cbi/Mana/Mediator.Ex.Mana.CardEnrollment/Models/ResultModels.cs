using Mediator.Ex.Mana.CardEnrollment.Models.SubModels;
using Mediator.Ex.Mana.CardEnrollment.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Mana.CardEnrollment.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItemWithValue> ErrorList { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubModels.ResultData ResultData { get; set; }

        public static Result Set(Message message, SuccessResponse response=null,List<ErrorItemWithValue> errorItems = null)
        {
            if (message == null) return null;

            return new Result()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,                                
                ResultData = SubModels.ResultData.Set(response),
                ErrorList = errorItems == null || !errorItems.Any() ? null : errorItems
            };
        }               
    }
}
