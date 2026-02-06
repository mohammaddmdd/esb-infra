namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.IbanInquiryResult.Models.InquiryPodAccountResponseModels
{
    public class ResultPodAccountInquiryData
    {
        public string ReferenceNumber { get; set; }

        public int Count { get; set; }

        public string Ott { get; set; }

        public ResultPodAccountInquiryAccount PodAccount { get; set; }
    }
}
