using ResultData = Mediator.Ex.Cge.ExportCommitmentInquiry.Models.SubModels.ResultData;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Cge.ExportCommitmentInquiry.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;

namespace Mediator.Ex.Cge.ExportCommitmentInquiry.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, Response response = null)
        {
            if (message is null)
                return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response)
            };
        }
    }
}
