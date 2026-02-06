
namespace Test.Unit.Mediators.IranianRanking.RegisterBasicReport.Models.SubModels
{
    public class ResultDataTest
    {
        public string RequestTrackingToken { get; set; }
        public static ResultDataTest Create(ResponseTest response)
        {
            if (response == null || response.Data == null || string.IsNullOrWhiteSpace(response.Data.RequestTrackingToken)) return null;
            return new ResultDataTest
            {
                RequestTrackingToken = response.Data.RequestTrackingToken
            };
        }
    }
}
