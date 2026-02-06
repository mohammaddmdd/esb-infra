using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Cbi.AcquirerInquiryIban.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }

    public class ResultSuccess : Result
    {
        internal static Result Create(Message message, Response responseModel, Result nonGovermentalResponse, string originalKey, bool acquirerInquiryIsGovernmentIban, bool showIsGovernmentIban, bool? isGovernmentIbanPattern)
        {
            return new ResultSuccess()
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Set(responseModel, nonGovermentalResponse, originalKey, acquirerInquiryIsGovernmentIban, showIsGovernmentIban, isGovernmentIbanPattern)
            };
        }
    }

    public class ResultFailed : Result
    {
        public static Result Create(Message message, List<ErrorItem> errorItems)
        {
            return new ResultFailed()
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ErrorList = errorItems
            };
        }

        public static Result Create(Message message, Response responseModel, Result nonGovermentalResponse, string originalKey, bool acquirerInquiryIsGovernmentIban, bool showIsGovernmentIban, bool? isGovernmentIbanPattern, List<ErrorItem> errorItems)
        {
            return new ResultFailed()
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Set(responseModel, nonGovermentalResponse, originalKey, acquirerInquiryIsGovernmentIban, showIsGovernmentIban, isGovernmentIbanPattern),
                ErrorList = errorItems
            };
        }
    }
}
