using Mediator.Ex.IranianRanking.GetStandardReport.Models;

namespace Mediator.Ex.IranianRanking.GetStandardReport.Models.SubModels
{
    public class ResultData
    {
        public StandardInquiryViewModelResult StandardInquiry { get; set; }

        public static ResultData Set(Response response, bool islegal)
        {
            if (response?.Data is null)
                return null;

            return islegal
                ? new ResultData() { StandardInquiry = LegalPersonStandardInquiryViewModelResult.Set(response.Data) }
                : new ResultData() { StandardInquiry = RealPersonStandardInquiryViewModelResult.Set(response.Data) };
        }
    }
}
