namespace Mediator.Ex.IranianRanking.GetInquiryStatsReport.Models.SubModels
{
    public class ResultData
    {
        public InquiryStatsReportResult InquiryStatsReport { get; set; }

        public static ResultData SetLegal(Response response)
        {
            if (response?.Data is null)
                return null;

            return new ResultData
            {
                InquiryStatsReport = LegalInquiryStatsReportResult.Set(response.Data)
            };
        }

        public static ResultData SetReal(Response response)
        {
            if (response?.Data is null)
                return null;

            return new ResultData
            {
                InquiryStatsReport = RealInquiryStatsReportResult.Set(response.Data)
            };
        }
    }
}
