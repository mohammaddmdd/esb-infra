using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.IssuePayaRequest.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
        public static string Set(Message message, SuccessResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Set(responseModel)
            }.ToJson();
        }
    }
    public class ResultData
    {
        public string TransactionDate { get; set; }
        public string UiReferenceNumber { get; set; }
        public string SourceDepositNumber { get; set; }
        public string DestIban { get; set; }
        public string Amount { get; set; }
        public string DestBank { get; set; }
        public string RemitterName { get; set; }
        public string BeneficaryName { get; set; }
        public string Description { get; set; }
        public string PaymentId { get; set; }
        public string CentralBankTransferDetailType { get; set; }
        public static ResultData Set(SuccessResponseModel responseModel)
        {
            return responseModel == null ? null : new ResultData
            {
                TransactionDate = responseModel.Date,
                UiReferenceNumber = responseModel.UiReferenceNumber,
                SourceDepositNumber = responseModel.SourceDepositNumber,
                DestIban = responseModel.DestinationIban,
                Amount = responseModel.TransferAmount,
                DestBank = responseModel.DestinationBankName,
                RemitterName = responseModel.RemitterName,
                BeneficaryName = responseModel.BeneficaryName,
                Description = responseModel.Purpose,
                PaymentId = responseModel.PaymentId,
                CentralBankTransferDetailType = responseModel.CentralBankTransferDetailType,
            };
        }
    }
}