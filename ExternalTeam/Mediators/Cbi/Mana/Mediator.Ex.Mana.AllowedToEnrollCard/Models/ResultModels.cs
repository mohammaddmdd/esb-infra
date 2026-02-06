using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ResultData = Mediator.Ex.Mana.AllowedToEnrollCard.Models.SubModels.ResultData;

namespace Mediator.Ex.Mana.AllowedToEnrollCard.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItemWithValue> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Set(Message message, SuccessedResponse successedResponse = null, List<ErrorItemWithValue> errorItems = null)
        {
            if (message == null)
                return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = ResultData.Set(successedResponse),
                ErrorList = errorItems == null || !errorItems.Any() ? null : errorItems
            };
        }
    }
}
