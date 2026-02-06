namespace Mediator.Ex.IranianRanking.GetCreditScoreReport.Models.SubModels
{
    public class ResultData
    {
        public ScoreReportResult ScoreReport { get; set; }

        public static ResultData Set(Response response, bool isLegal)
        {
            if (response?.Data is null) return null;

            return isLegal ? new ResultData { ScoreReport = LegalScoreReportResult.Set(response.Data) } : new ResultData { ScoreReport = RealScoreReportResult.Set(response.Data) };
        }
    }
}
