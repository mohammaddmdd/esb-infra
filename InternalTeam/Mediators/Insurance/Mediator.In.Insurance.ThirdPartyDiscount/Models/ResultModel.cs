using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Insurance.ThirdPartyDiscount.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }

        public static string Set(Message message, List<ResponseModel> responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = Result.Set(responseModel)
            }.ToJson();
        }
    }

    public class Result
    {
        public int? DiscountStatus { get; set; }
        public string DiscountStatusTitle { get; set; }
        public int? DriverDamage { get; set; }
        public int? LifeDamageNumber { get; set; }
        public int? FinancialDamageNumber { get; set; }
        public int? DriverDamageNumber { get; set; }

        public static List<Result> Set(List<ResponseModel> responseModel)
        {
            return responseModel?.Select(item => new Result
            {
                DiscountStatus = item.Id,
                DiscountStatusTitle = item.Title,
                DriverDamage = item.IsSarneshin,
                LifeDamageNumber = item.TedadJaani,
                FinancialDamageNumber = item.TedadMaali,
                DriverDamageNumber = item.TedadSarneshin
            }).ToList();
        }
    }
}
