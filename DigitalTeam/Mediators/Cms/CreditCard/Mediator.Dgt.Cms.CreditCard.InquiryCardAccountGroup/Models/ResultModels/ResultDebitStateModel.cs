using Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResultModels
{
    public class ResultDebitState
    {
        public long? State { get; set; }

        public long? CycleType { get; set; }

        public long? CycleCount { get; set; }

        public string TopicCode { get; set; }

        public static ResultDebitState Create(ResponseDebitState data)
        {
            if (data is null)
                return null;

            return new ResultDebitState()
            {
                State = data.State,
                CycleType = data.CycleType,
                TopicCode = data.TopicCode,
                CycleCount = data.CycleCount
            };
        }
    }
}
