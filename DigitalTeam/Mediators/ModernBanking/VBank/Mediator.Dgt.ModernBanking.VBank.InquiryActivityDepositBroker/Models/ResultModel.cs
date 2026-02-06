using Mediator.Dgt.ModernBanking.VBank.InquiryActivityDepositBroker.Models.ResponseModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryActivityDepositBroker.Models
{
    internal class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        internal static Result Create(Message message, List<ErrorItem> errors, List<ResponseActivityDepositBroker> activityDepositBroker, bool isSuccess)
        {
            if (message == null)
                return null;

            return new Result()
            {
                IsSuccess = isSuccess,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Create(activityDepositBroker),
                ErrorList = errors
            };
        }
    }
}