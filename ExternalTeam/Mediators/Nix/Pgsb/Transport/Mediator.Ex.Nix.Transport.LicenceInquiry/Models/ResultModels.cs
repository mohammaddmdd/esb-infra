using ResultData = Mediator.Ex.Nix.Transport.LicenceInquiry.Models.SubModels.IResultData;
using Mediator.Ex.Nix.Transport.LicenceInquiry.Models.SubModels;
using Mediator.Ex.Nix.Transport.LicenceInquiry.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Transport.LicenceInquiry.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result CreateSuccess(Message message, SuccessResponse response = null, string requestId = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = SuccessResultData.Create(response?.Result?.Data?.Data, requestId)
            };
        }

        public static Result CreateUnSuccess(Message message, string requestId = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = UnSuccessResultData.Create(requestId)
            };
        }
    }
}
