using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.ReceiveWithFileAggregator.Models.SubModels
{
    public class ResultData
    {
        public List<ScoreReportResult> ScoreReports { get; set; }

        public static ResultData Create(List<ScoreReportResult> scoreReports)
        {
            return new ResultData()
            {
                ScoreReports = scoreReports
            };
        }
    }            
}
