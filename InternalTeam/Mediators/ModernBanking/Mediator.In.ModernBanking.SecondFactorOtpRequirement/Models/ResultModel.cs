using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.In.ModernBanking.SecondFactorOtpRequirement.Models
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

        public static string Set(Message message, bool? responseModel = null, UnsuccessResponseModel unsuccessResponseModel = null)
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
            if (unsuccessResponseModel?.Validations?.SourceDepositNumber == null &&
                unsuccessResponseModel?.Validations?.DestDepositNumber == null &&
                unsuccessResponseModel?.Validations?.Amount == null &&
                unsuccessResponseModel?.Validations?.CurrencyIsoCode == null &&
                unsuccessResponseModel?.Validations?.TransactionType == null)
            {
                return null;
            }

            var errorItems = new List<ErrorItem>();
            if (unsuccessResponseModel?.Validations?.SourceDepositNumber != null && unsuccessResponseModel.Validations.SourceDepositNumber.Any())
            {
                foreach (var sourceDepositNumber in unsuccessResponseModel.Validations.SourceDepositNumber)
                {
                    var errorItem = new ErrorItem { Desc = sourceDepositNumber, Code = 1038, ParamName = "SourceDepositNumber", ParamPath = "SourceDepositNumber" };
                    errorItems.Add(errorItem);
                }
            }

            if (unsuccessResponseModel?.Validations?.DestDepositNumber != null && unsuccessResponseModel.Validations.DestDepositNumber.Any())
            {
                foreach (var destDepositNumber in unsuccessResponseModel.Validations.DestDepositNumber)
                {
                    var errorItem = new ErrorItem { Desc = destDepositNumber, Code = 1038, ParamName = "DestDepositNumber", ParamPath = "DestDepositNumber" };
                    errorItems.Add(errorItem);
                }
            }

            if (unsuccessResponseModel?.Validations?.Amount != null && unsuccessResponseModel.Validations.Amount.Any())
            {
                foreach (var amount in unsuccessResponseModel.Validations.Amount)
                {
                    var errorItem = new ErrorItem { Desc = amount, Code = 1038, ParamName = "Amount", ParamPath = "Amount" };
                    errorItems.Add(errorItem);
                }
            }

            if (unsuccessResponseModel?.Validations?.CurrencyIsoCode != null && unsuccessResponseModel.Validations.CurrencyIsoCode.Any())
            {
                foreach (var currencyIsoCode in unsuccessResponseModel.Validations.CurrencyIsoCode)
                {
                    var errorItem = new ErrorItem { Desc = currencyIsoCode, Code = 1038, ParamName = "CurrencyIsoCode", ParamPath = "CurrencyIsoCode" };
                    errorItems.Add(errorItem);
                }
            }

            if (unsuccessResponseModel?.Validations?.TransactionType != null && unsuccessResponseModel.Validations.TransactionType.Any())
            {
                foreach (var transactionType in unsuccessResponseModel.Validations.TransactionType)
                {
                    var errorItem = new ErrorItem { Desc = transactionType, Code = 1038, ParamName = "TransactionType", ParamPath = "TransactionType" };
                    errorItems.Add(errorItem);
                }
            }

            return errorItems;
        }
    }

    public class ResultData
    {
        public string SecondFactorOtpRequired { get; set; }

        public static ResultData Set(bool? responseModel)
        {
            return responseModel == null ? null : new ResultData
            {
                SecondFactorOtpRequired = responseModel.ToString()
            };
        }
    }
}
