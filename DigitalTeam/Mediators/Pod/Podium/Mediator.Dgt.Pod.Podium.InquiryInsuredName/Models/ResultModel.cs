using Mediator.Dgt.Pod.Podium.InquiryInsuredName.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.InquiryInsuredName.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.InquiryInsuredName.Models
{
    internal class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, Response response, List<ResponseInsurance> responseInsuranc)
        {
            if (message == null)
                return null;

            return new Result()
            {
                IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response, responseInsuranc)
            };
        }
    }
}