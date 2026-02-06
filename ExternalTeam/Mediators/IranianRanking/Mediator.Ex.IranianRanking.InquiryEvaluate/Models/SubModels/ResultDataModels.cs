namespace Mediator.Ex.IranianRanking.InquiryEvaluate.Models.SubModels
{
    public class ResultData
    {
        public EvaluateInquiryViewModelResult EvaluateInquiry { get; set; }

        public static ResultData SetLegal(Response response)
        {
            if (response?.Data is null)
                return null;

            return new ResultData
            {
                EvaluateInquiry = LegalPersonAdvanceInquiryViewModelResult.Set(response.Data)
            };
        }

        public static ResultData SetReal(Response response)
        {
            if (response?.Data is null)
                return null;

            return new ResultData
            {
                EvaluateInquiry = RealPersonAdvanceInquiryViewModelResult.Set(response.Data)
            };
        }
    }
}
