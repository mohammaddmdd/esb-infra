using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using EsbResultData = Mediator.Ex.Mana.CardModify.Models.SubModels.ResultData;

namespace Mediator.Ex.Mana.CardModify.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EsbResultData ResultData { get; set; }
        public List<ErrorItemWithValue> ErrorList { get; set; }       

        internal static Result Create(Message message, SuccessResponse successResponse = null, List<ErrorItemWithValue> errorItems = null)
        {
            if (message == null)
                return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = EsbResultData.Create(successResponse),
                ErrorList = errorItems == null || !errorItems.Any() ? null : errorItems
            };
        }
    }
}
