using ResultData=Mediator.Ex.Sitaad.Refahi.Tbc.Models.SubModels.ResultData;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Sitaad.Refahi.Tbc.Shared;
using Mediator.Ex.Sitaad.Refahi.Tbc.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Refahi.Tbc.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItems> ErrorList { get; set; }

        public static Result Create(Message message, string tbc = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.Create(tbc)
            };
        }
    }

}
