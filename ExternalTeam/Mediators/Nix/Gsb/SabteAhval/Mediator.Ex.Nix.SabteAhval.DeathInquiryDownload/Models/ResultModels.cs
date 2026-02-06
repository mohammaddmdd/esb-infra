using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Nix.SabteAhval.DeathInquiryDownload.Shared;
using Mediator.Ex.Nix.SabteAhval.DeathInquiryDownload.Models.SubModels;
using IResultData = Mediator.Ex.Nix.SabteAhval.DeathInquiryDownload.Models.SubModels.IResultData;

namespace Mediator.Ex.Nix.SabteAhval.DeathInquiryDownload.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public IResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result CreateSuccess(Message message, string traceId, DownloadResult response = null)
        {
            if (message == null) 
                return null;
            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = true,
                ResultData = SuccessResultData.Create(response, traceId)
            };
        }

        public static Result CreateUnSuccess(Message message, string traceId)
        {
            if (message == null)
                return null;
            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = false,
                ResultData = FailedResultData.Create(traceId)
            };
        }
    }
}
