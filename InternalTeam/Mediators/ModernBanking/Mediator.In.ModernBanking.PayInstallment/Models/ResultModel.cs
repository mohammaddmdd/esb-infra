using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;

namespace Mediator.In.ModernBanking.PayInstallment.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }


        public static string SetFailed(ResponseModel response, Message message)
        {
            return new ResultModel()
            {
                IsSuccess = false,
                Message = !string.IsNullOrEmpty(response.message) ? response.message : message.FaMessage,
                RsCode = message.RsCode
            }.ToJson();
        }
        public static string SetSuccess(ResponseModel responseModel, Message message)
        {
            return new ResultModel()
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = new ResultDataModel()
                {
                    PaidAmount =responseModel.PaidAmount,
                    RequestId = responseModel.RequestId,
                    SourceDepositNumber = responseModel.SourceDepositNumber,
                    TransactionDate = responseModel.TransactionDate,
                    LoanNumber= responseModel.LoanNumber
                }
            }.ToJson();

        }

    }
}
