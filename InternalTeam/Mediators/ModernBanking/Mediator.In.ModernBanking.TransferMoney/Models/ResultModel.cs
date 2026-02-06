using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.TransferMoney.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ErrorItem> ErrorList { get; set; }

        public static string Set(Message message, SuccessResponseModel responseModel = null, UnsuccessResponseModel unsuccessResponseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Set(responseModel),
                ErrorList = GenerateErrorListItem(unsuccessResponseModel)
            }.ToJson();
        }

        public static List<ErrorItem> GenerateErrorListItem(UnsuccessResponseModel unsuccessResponseModel)
        {
            if (unsuccessResponseModel == null || unsuccessResponseModel.Validations == null || !unsuccessResponseModel.Validations.Any())
            {
                return null;
            }

            var errorItems = new List<ErrorItem>();
            foreach (var validation in unsuccessResponseModel.Validations)
            {
                var paramName = validation.Key.Split('.').Last();
                var errorItem = new ErrorItem { Code = 1038, ParamName = paramName, Desc = unsuccessResponseModel.Message };
                errorItems.Add(errorItem);
            }
            return errorItems;
        }
    }

    public class ResultData
    {
        public string Id { get; set; }
        public string SourceDepositNumber { get; set; }
        public string DestDepositNumber { get; set; }
        public string DestDepositOwner { get; set; }
        public string TransactionDate { get; set; }
        public string Amount { get; set; }
        public string UiReferenceNumber { get; set; }

        public static ResultData Set(SuccessResponseModel responseModel)
        {
            return responseModel == null ? null : new ResultData
            {
                Id = responseModel.Id,
                SourceDepositNumber = responseModel.SourceDepositNumber,
                DestDepositNumber = responseModel.DestDepositNumber,
                DestDepositOwner = responseModel.DestDepositOwner,
                TransactionDate = responseModel.TransactionDate,
                Amount = responseModel.Amount,
                UiReferenceNumber = responseModel.UiReferenceNumber
            };
        }
    }
}
