namespace Mediator.Ex.IranianRanking.RegCreditScoreCalcReport.Models.SubModels
{
    public class ResultData
    {
        public string RequestTrackingToken { get; set; }

        public static ResultData Set(Response response)
        {
            if (response?.Data is null || string.IsNullOrWhiteSpace(response.Data.RequestTrackingToken)) return null;

            return new ResultData
            {
                RequestTrackingToken = response.Data.RequestTrackingToken,
            };
        }
    }
}
