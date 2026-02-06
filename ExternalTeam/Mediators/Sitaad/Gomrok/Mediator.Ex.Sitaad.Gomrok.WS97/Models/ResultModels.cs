using ResultData=Mediator.Ex.Sitaad.Gomrok.WS97.Models.Submodels.ResultData;
using Mediator.Ex.Sitaad.Gomrok.WS97.Models.Submodels;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Sitaad.Gomrok.WS97.Shared;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Gomrok.WS97.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<string> ErrorList { get; set; }

        public static Result Create(Message message, Response response = null, List<string> errors = null)
        {
            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response),
                ErrorList = errors
            };
        }
    }
}
