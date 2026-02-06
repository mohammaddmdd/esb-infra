using ResultData=Mediator.Ex.Barat.CancelCode.Models.SubModels.ResultData;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Barat.CancelCode.Shared;
using Newtonsoft.Json;

namespace Mediator.Ex.Barat.CancelCode.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<string> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, Response response)
        {
            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response)
            };
        }
    }
}
