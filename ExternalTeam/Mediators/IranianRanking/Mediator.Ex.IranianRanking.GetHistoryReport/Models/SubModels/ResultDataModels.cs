namespace Mediator.Ex.IranianRanking.GetHistoryReport.Models.SubModels
{
    public class ResultData
    {
        public HistoryInquiryResult HistoryInquiry { get; set; }

        public static ResultData SetLegal(Response response)
        {
            if (response?.Data is null)
                return null;

            return new ResultData
            {
                HistoryInquiry = LegalHistoryInquiryResult.Set(response.Data)
            };
        }

        public static ResultData SetReal(Response response)
        {
            if (response?.Data is null)
                return null;

            return new ResultData
            {
                HistoryInquiry = RealHistoryInquiryResult.Set(response.Data)
            };
        }
    }
}

