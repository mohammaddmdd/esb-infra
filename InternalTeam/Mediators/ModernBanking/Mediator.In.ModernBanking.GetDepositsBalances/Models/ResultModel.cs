using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.In.ModernBanking.GetDepositsBalances.Models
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

        public static string Set(Message message, List<ResponseModel> responseModel = null, UnsuccessResponseModel unsuccessResponseModel = null)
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
                var paramPath = validation.Key.Split('.').Last();
                var errorItem = new ErrorItem { Desc = validation.Value.First(), Code = 1038, ParamName = "DepositNumbers", ParamPath = paramPath };
                errorItems.Add(errorItem);
            }
            return errorItems;
        }
    }

    public class ResultData
    {
        public List<Result> Result { get; set; }

        public static ResultData Set(List<ResponseModel> responseModel)
        {
            return responseModel == null ? null : new ResultData
            {
                Result = responseModel.Select(item => new Result
                {
                    DepositAmountInfos = item.DepositAmountInfos?.Select(depositAmountInfo => new DepositAmountInfoModel
                    {
                        CurrencyName = depositAmountInfo.CurrencyName,
                        CurrencyISOCode = depositAmountInfo.CurrencyISOCode,
                        CurrencySwiftCode = depositAmountInfo.CurrencySwiftCode,
                        Amount = depositAmountInfo.Amount,
                        WithdrawableAmount = depositAmountInfo.WithdrawableAmount
                    }).ToList(),
                    DepositNumber = item.DepositNumber,
                    IsSuccess = item.IsSuccess,
                    Message = item.Message,
                    RsCode = item.RsCode
                }).ToList()
            };
        }
    }

    public class Result
    {
        public List<DepositAmountInfoModel> DepositAmountInfos { get; set; }
        public string DepositNumber { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
    }

    public class DepositAmountInfoModel
    {
        public string CurrencyName { get; set; }
        public string CurrencyISOCode { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string Amount { get; set; }
        public string WithdrawableAmount { get; set; }
    }
}
