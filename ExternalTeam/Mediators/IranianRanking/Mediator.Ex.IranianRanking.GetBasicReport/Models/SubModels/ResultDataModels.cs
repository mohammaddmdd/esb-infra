namespace Mediator.Ex.IranianRanking.GetBasicReport.Models.SubModels
{

    public class ResultDataRealPerson
    {
        public BaseInquiryResultRealPerson BaseInquiry { get; set; }

        public static ResultDataRealPerson Create(Response response)
        {
            if (response == null || response.Data == null) return null;

            return new ResultDataRealPerson
            {

                BaseInquiry = BaseInquiryResultRealPerson.Create(response.Data)
            };
        }
    }

    public class ResultDataLegalPerson
    {
        public BaseInquiryResultLegalPerson BaseInquiry { get; set; }

        public static ResultDataLegalPerson Create(Response response)
        {
            if (response == null || response.Data == null) return null;

            return new ResultDataLegalPerson
            {

                BaseInquiry = BaseInquiryResultLegalPerson.Create(response.Data)
            };
        }
    }
}
