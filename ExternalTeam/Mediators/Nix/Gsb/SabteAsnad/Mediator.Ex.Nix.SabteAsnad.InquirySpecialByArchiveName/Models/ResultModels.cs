using ResultData = Mediator.Ex.Nix.SabteAsnad.InquirySpecialByArchiveName.Models.SubModels.ResultData;
using Mediator.Ex.Nix.SabteAsnad.InquirySpecialByArchiveName.Models.SubModels;
using Mediator.Ex.Nix.SabteAsnad.InquirySpecialByArchiveName.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAsnad.InquirySpecialByArchiveName.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, InquirySpecialByArchiveNameResult response = null, string traceId = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.Create(response, traceId)
            };
        }       
    }
}

