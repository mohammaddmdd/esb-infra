using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
{
    public class ResultSettlementLog
    {
        public bool? Success { get; set; }

        public string Message { get; set; }

        public string Date { get; set; }

        public static ResultSettlementLog Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultSettlementLog() { };
        }
    }
}