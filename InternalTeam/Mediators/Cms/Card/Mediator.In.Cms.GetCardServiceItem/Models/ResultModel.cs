using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace Mediator.In.Cms.GetCardServiceItem.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
        public static string Set(Message message, ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = responseModel == null ? null : ResultData.Set(responseModel),
            }.ToJson();
        }
    }
    public class ResultData
    {
        public List<Result> Result { get; set; }
        public static ResultData Set(ResponseModel responseModel)
        {
            return new ResultData
            {
                Result = responseModel.CardServices?.CardServiceTransactionLimitVO?.Select(x => new Result
                {
                    Id = x.Id,
                    AmountOrCount = x.AmountOrCount,
                    CycleCount = x.CycleCount,
                    CurrencyDesc = x.CurrencyDesc,
                    ValueOfOnUs = x.ValueOfOnUs,
                    Cycle = x.Cycle,
                    Currency = x.Currency,
                    Type = x.Type,
                    IfxTypeFilters = x.IfxTypeFilters,
                    TerminalTypeFilters = x.TerminalTypeFilters,
                    ApplyTransactionFilter = x.ApplyTransactionFilter,
                    ApplyPinValidationTypeFilter = x.ApplyPinValidationTypeFilter,
                    IsAllowedPinValidation = x.IsAllowedPinValidation,
                    PinValidationTypeFilter = x.PinValidationTypeFilter
                }).ToList()

            };
        }
    }
    public class Result
    {
        public string Id { get; set; }
        public string AmountOrCount { get; set; }
        public string CycleCount { get; set; }
        public string CurrencyDesc { get; set; }
        public string ValueOfOnUs { get; set; }
        public string Cycle { get; set; }
        public string Currency { get; set; }
        public string Type { get; set; }
        public string IfxTypeFilters { get; set; }
        public string TerminalTypeFilters { get; set; }
        public bool ApplyTransactionFilter { get; set; }
        public bool ApplyPinValidationTypeFilter { get; set; }
        public bool IsAllowedPinValidation { get; set; }
        public string PinValidationTypeFilter { get; set; }
    }
}
