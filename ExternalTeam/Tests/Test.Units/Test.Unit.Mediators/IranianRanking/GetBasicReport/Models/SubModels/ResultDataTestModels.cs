
namespace Test.Unit.Mediators.IranianRanking.GetBasicReport.Models.SubModels
{
    public class ResultDataRealPersonTest
    {
        public BaseInquiryResultRealPersonTest BaseInquiry { get; set; }
        public static ResultDataRealPersonTest Create(ResponseTest response)
        {
            if (response == null || response.Data == null) return null;
            return new ResultDataRealPersonTest
            {

                BaseInquiry = BaseInquiryResultRealPersonTest.Create(response.Data)
            };
        }
    }
    public class ResultDataLegalPersonTest
    {
        public BaseInquiryResultTest BaseInquiry { get; set; }
        public static ResultDataLegalPersonTest Create(ResponseTest response)
        {
            if (response == null || response.Data == null) return null;
            return new ResultDataLegalPersonTest
            {

                BaseInquiry = BaseInquiryResultLegalPersonTest.Create(response.Data)
            };
        }
    }
}
