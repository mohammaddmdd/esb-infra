using Mediator.DeterminePodStatus.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.DeterminePodStatus.Models
{
    public interface IResponseBody { }

    public class Result : IResponseBody
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public string TransactionDate { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)] 
        public string TransactionNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionCode { get; set; }

        public static string SetSuccessResult(Message message, ICTPodReturnVO responseModel = null)
        {
            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                TransactionCode = responseModel?.transactionCode,
                TransactionNumber = responseModel?.IctPodResultVO?.TransactionNumber,
                TransactionDate = responseModel?.responseDateTime
            }.ToJson();
        }
        public static string SetUnsuccessResult(Message message, string responseDateTime)
        {
            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                TransactionDate = responseDateTime
            }.ToJson();
        }
    }
}

