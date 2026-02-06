namespace Mediator.Ex.IranianRanking.GetAdvanceReport.Models.SubModels
{
    public class ResultData
    {
        public AdvanceInquiryViewModelResult AdvanceInquiry { get; set; }

        public static ResultData SetLegal(Response response)
        {
            if (response?.Data is null)
                return null;

            return new ResultData
            {
                AdvanceInquiry = LegalPersonAdvanceInquiryViewModelResult.Set(response.Data)
            };
        }

        public static ResultData SetReal(Response response)
        {
            if (response?.Data is null)
                return null;

            return new ResultData
            {
                AdvanceInquiry = RealPersonAdvanceInquiryViewModelResult.Set(response.Data)
            };
        }
    }
}
