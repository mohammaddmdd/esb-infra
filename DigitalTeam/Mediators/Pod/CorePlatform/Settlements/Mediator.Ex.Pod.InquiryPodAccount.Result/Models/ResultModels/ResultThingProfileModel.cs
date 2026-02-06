using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
{
    public class ResultThingProfile
    {
        public ResultRelatedUser RelatedUser { get; set; }

        public ResultOwner Owner { get; set; }

        public ResultCreator Creator { get; set; }

        public string Type { get; set; }

        public string Metadata { get; set; }

        public static ResultThingProfile Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultThingProfile() { };
        }
    }
}