using System;

namespace Mediator.In.Core.LastCalculationPeriodInfo.Models
{
    public class ResponseModel
    {
        public int StatusCode { get; set; }
        public string StatusMessage { get; set; }
        public Result Result { get; set; }
        public string[] Errors { get; set; }
    }

    public class Result
    {
        public string LastFourMonthPeriodInstanceCalculated { get; set; }
        public string CurrentLevelName { get; set; }
        public string LastLevel { get; set; }
        public string NextLevelName { get; set; }
        public string AvarageBalanceFourMonth { get; set; }
        public string LastBalance { get; set; }
        public string TotalFourMonthPeriodScore { get; set; }
        public string LastFourMonthDurationPoint { get; set; }
        public string TotalOneMonthPeriodScore { get; set; }
        public string OneMonthPeriodScore { get; set; }
        public string NextLevelMinimumPoint { get; set; }
        public string NextLevelMinimumAmount { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }
}
