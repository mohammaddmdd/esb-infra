using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
{
    public class ResultJob
    {
        public long? Id { get; set; }

        public string JobType { get; set; }

        public string Description { get; set; }

        public string CreationDate { get; set; }

        public bool? Deleted { get; set; }

        public static ResultJob Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultJob() { };
        }
    }
}