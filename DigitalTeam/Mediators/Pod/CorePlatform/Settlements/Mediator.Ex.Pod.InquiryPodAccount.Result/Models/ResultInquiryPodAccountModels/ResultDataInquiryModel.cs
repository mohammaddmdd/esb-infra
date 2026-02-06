namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels
{
    public class ResultDataInquiry
    {
        public string ReferenceNumber { get; set; }

        public int Count { get; set; }

        public string Ott { get; set; }

        public ResultInquiryAccount PodAccount { get; set; }
    }
}