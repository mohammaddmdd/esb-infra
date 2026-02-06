using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.LastCalculationPeriodInfo.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EsbResult ResultData { get; set; }

        public static string Set(Message message, ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = EsbResult.Set(responseModel)
            }.ToJson();
        }
    }

    public class EsbResult
    {
        public string LastFourMonthPeriodInstanceCalculated { get; set; }
        public string CurrentLevel { get; set; }
        public string LastLevel { get; set; }
        public string NextLevel { get; set; }
        public string AvarageBalanceFourMonth { get; set; }
        public string LastBalance { get; set; }
        public string TotalFourMonthPeriodScore { get; set; }
        public string LastFourMonthScore { get; set; }
        public string TotalOneMonthPeriodScore { get; set; }
        public string LastOneMonthScore { get; set; }
        public string NextLevelMinimumScore { get; set; }
        public string NextLevelMinimumAmount { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }

        public static EsbResult Set(ResponseModel responseModel)
        {
            return responseModel?.Result == null ? null : new EsbResult
            {
                LastFourMonthPeriodInstanceCalculated = responseModel.Result?.LastFourMonthPeriodInstanceCalculated,
                CurrentLevel = responseModel.Result?.CurrentLevelName,
                LastLevel = responseModel.Result?.LastLevel,
                NextLevel = responseModel.Result?.NextLevelName,
                AvarageBalanceFourMonth = responseModel.Result?.AvarageBalanceFourMonth,
                LastBalance = responseModel.Result?.LastBalance,
                TotalFourMonthPeriodScore = responseModel.Result?.TotalFourMonthPeriodScore,
                LastFourMonthScore = responseModel.Result?.LastFourMonthDurationPoint,
                TotalOneMonthPeriodScore = responseModel.Result?.TotalOneMonthPeriodScore,
                LastOneMonthScore = responseModel.Result?.OneMonthPeriodScore,
                NextLevelMinimumScore = responseModel.Result?.NextLevelMinimumPoint,
                NextLevelMinimumAmount = responseModel.Result?.NextLevelMinimumAmount,
                FromDate = responseModel.Result?.FromDate,
                ToDate = responseModel.Result?.ToDate
            };
        }
    }
}
