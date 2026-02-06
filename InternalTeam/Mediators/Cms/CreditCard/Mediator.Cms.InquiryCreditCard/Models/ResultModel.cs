using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Cms.InquiryCreditCard.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, SuccessResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModel)
            }.ToJson();
        }
    }

    public class Result
    {
        public string RequestDate { get; set; }
        public string FileNumber { get; set; }
        public string CardAccountState { get; set; }
        public string CardAccountExpireDate { get; set; }
        public string CardPAN { get; set; }
        public string CardState { get; set; }
        public string CardExpireDate { get; set; }
        public string ErrorMessage { get; set; }
        public string CardAccountStateCode { get; set; }
        public string ErrorCode { get; set; }

        public static List<Result> Set(SuccessResponseModel responseModel)
        {
            return responseModel?.InquiryCardAccounts?.Select(card => new Result
            {
                RequestDate = card.CardIssuanceRequestDate,
                FileNumber = card.FileNumber,
                CardAccountState = card.CardAccountState,
                CardAccountExpireDate = card.CardAccountExpireDate,
                CardPAN = card.CardPAN,
                CardState = card.CardAccountState,
                CardExpireDate = card.CardExpireDate,
                ErrorMessage = card.ErrorMessage,
                CardAccountStateCode = card.CardAccountStateCode,
                ErrorCode = card.ErrorCode
            }).ToList();
        }
    }
}
