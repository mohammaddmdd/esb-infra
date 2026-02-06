namespace Mediator.Ex.IranianRanking.RegInquiryStatsReport.Models.SubModels
{
    public class ResultData
    {
        public string RequestTrackingToken { get; set; }
        public static ResultData Create(Response response)
        {
            if (response?.Data == null || string.IsNullOrWhiteSpace(response.Data.RequestTrackingToken)) return null;
            return new ResultData
            {
                RequestTrackingToken = response.Data.RequestTrackingToken
            };
        }
    }
}
