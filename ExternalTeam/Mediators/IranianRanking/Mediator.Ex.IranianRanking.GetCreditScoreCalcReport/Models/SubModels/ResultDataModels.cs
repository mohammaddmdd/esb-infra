namespace Mediator.Ex.IranianRanking.GetCreditScoreCalcReport.Models.SubModels
{
    public class ResultData
    {
        public ScoreCalcDataReportResult ScoreCalcDataReport { get; set; }        

        public static ResultData SetLegal(Response response)
        {
            if (response?.Data is null)
                return null;

            return new ResultData
            {
                ScoreCalcDataReport = LegalScoreReportResult.Set(response.Data)
            };
        }

        public static ResultData SetReal(Response response)
        {
            if (response?.Data is null)
                return null;

            return new ResultData
            {
                ScoreCalcDataReport = RealScoreReportResult.Set(response.Data)
            };
        }
    }
}
