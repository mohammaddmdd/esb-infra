using ResultData = Mediator.Ex.Sitaad.QoveGhazaeiye.GetData.Models.SubModels.ResultData;
using Mediator.Ex.Sitaad.QoveGhazaeiye.GetData.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;
using Mediator.Ex.Sitaad.QoveGhazaeiye.GetData.Models.SubModels;

namespace Mediator.Ex.Sitaad.QoveGhazaeiye.GetData.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, Data data = null)
        {
            if (message is null) 
                return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                ResultData = ResultData.Set(data)
            };
        }
    }
}
