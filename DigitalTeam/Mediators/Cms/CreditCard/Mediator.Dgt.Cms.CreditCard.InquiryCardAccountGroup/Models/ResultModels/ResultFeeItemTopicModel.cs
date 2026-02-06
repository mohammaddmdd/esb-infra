using Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResultModels
{
    public class ResultFeeItemTopic
    {
        public string TopicCode { get; set; }

        public long? Priority { get; set; }

        public long? Percent { get; set; }

        public static ResultFeeItemTopic Create(ResponseFeeItemTopic data)
        {
            if (data is null)
                return null;

            return new ResultFeeItemTopic()
            {
                TopicCode = data.TopicCode,
                Priority = data.Priority,
                Percent = data.Percent
            };
        }
    }
}
