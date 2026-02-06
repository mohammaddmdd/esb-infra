using Mediator.Dgt.PodDgt.InquiryDebit.Models.ResponseModels;
namespace Mediator.Dgt.PodDgt.InquiryDebit.Models.ResultModels
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultInquiryDebit InquiryDebitResult { get; set; }

        public static ResultData Set(Response response, ResponseInquiryDebitResult inquiryDebitResult = null)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                Ott = string.IsNullOrWhiteSpace(response.Ott) ? null : response.Ott,
                ReferenceNumber = string.IsNullOrWhiteSpace(response.ReferenceNumber) ? null : response.ReferenceNumber,
                Count = response.Count,
                InquiryDebitResult = ResultInquiryDebit.Set(inquiryDebitResult)
            };
        }
    }
}
