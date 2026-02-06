using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.ModernBanking.GetLoans.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static string Set(Message message, List<SuccessResponseModel> responseModel = null)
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
        public List<Result> Result { get; set; }

        public static ResultData Set(List<SuccessResponseModel> responseModel)
        {
            return responseModel == null ? null : new ResultData
            {
                Result = responseModel.Select(item => new Result
                {
                    Kind = item.Kind,
                    StartDate = item.StartDate,
                    EndDate = item.EndDate,
                    State = item.State,
                    StateNumber = item.StateNumber.ToString(),
                    MainAmount = new AmountModel
                    {
                        Amount = item.MainAmount?.Amount,
                        CurrencySwiftCode = item.MainAmount?.CurrencySwiftCode,
                        CurrencyIsoCode = item.MainAmount?.CurrencyIsoCode,
                        CurrencyName = item.MainAmount?.CurrencyName,
                        BlockedAmount = item.MainAmount?.BlockedAmount,
                        InterestBlockedAmount = item.MainAmount?.InterestBlockedAmount
                    },
                    RemainAmount = new AmountModel
                    {
                        Amount = item.RemainAmount?.Amount,
                        CurrencySwiftCode = item.RemainAmount?.CurrencySwiftCode,
                        CurrencyIsoCode = item.RemainAmount?.CurrencyIsoCode,
                        CurrencyName = item.RemainAmount?.CurrencyName,
                        BlockedAmount = item.RemainAmount?.BlockedAmount,
                        InterestBlockedAmount = item.RemainAmount?.InterestBlockedAmount
                    },
                    NextDateOfInstallment = item.NextDateOfInstallment,
                    CustomerName = item.CustomerName,
                    StartDateObject = item.StartDateObject,
                    EndDateObject = item.EndDateObject,
                    LoanState = item.LoanState.ToString(),
                    IsPaid = item.IsPaid.ToString(),
                    Number = item.Number,
                    RespiteSerial = item.RespiteSerial,
                    Name = item.Name,
                    CustomerNumber = item.CustomerNumber
                }).ToList()
            };
        }
    }

    public class Result
    {
        public string Kind { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string State { get; set; }
        public string StateNumber { get; set; }
        public AmountModel MainAmount { get; set; }
        public AmountModel RemainAmount { get; set; }
        public string NextDateOfInstallment { get; set; }
        public string CustomerNumber { get; set; }
        public string StartDateObject { get; set; }
        public string EndDateObject { get; set; }
        public string LoanState { get; set; }
        public string IsPaid { get; set; }
        public string Number { get; set; }
        public string RespiteSerial { get; set; }
        public string Name { get; set; }
        public string CustomerName { get; set; }
    }

    public class AmountModel
    {
        public string Amount { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string CurrencyIsoCode { get; set; }
        public string CurrencyName { get; set; }
        public string BlockedAmount { get; set; }
        public string InterestBlockedAmount { get; set; }
    }
}
