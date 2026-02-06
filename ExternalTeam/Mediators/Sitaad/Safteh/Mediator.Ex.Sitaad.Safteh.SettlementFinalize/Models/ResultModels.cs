using Mediator.Ex.Sitaad.Safteh.SettlementFinalize.Models.SubModels;
using Mediator.Ex.Sitaad.Safteh.SettlementFinalize.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using EsbResultData = Mediator.Ex.Sitaad.Safteh.SettlementFinalize.Models.SubModels.ResultData;

namespace Mediator.Ex.Sitaad.Safteh.SettlementFinalize.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EsbResultData ResultData { get; set; }
        public List<string> ErrorList { get; set; }

        public static Result Create(Message message, Info info = null, List<string> errors = null)
        {
            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                ResultData = EsbResultData.Create(info),
                ErrorList = errors
            };
        }
    }
}
