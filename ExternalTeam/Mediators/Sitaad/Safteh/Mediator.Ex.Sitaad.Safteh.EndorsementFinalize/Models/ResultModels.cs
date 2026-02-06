using Newtonsoft.Json;
using Mediator.Ex.Sitaad.Safteh.EndorsementFinalize.Models.SubModels;
using Mediator.Ex.Sitaad.Safteh.EndorsementFinalize.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using EsbResultData = Mediator.Ex.Sitaad.Safteh.EndorsementFinalize.Models.SubModels.ResultData;

namespace Mediator.Ex.Sitaad.Safteh.EndorsementFinalize.Models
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
// Note: The code search result uses ErrorItem, but for this API, a simple string list is used for errors unless ErrorItem is defined elsewhere.