using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResultModels
{
    public class ResultThingProfile
    {
        public ResultRelatedUser RelatedUser { get; set; }

        public ResultOwner Owner { get; set; }

        public ResultCreator Creator { get; set; }

        public string Type { get; set; }

        public string Metadata { get; set; }

        public static ResultThingProfile Create(ResponseThingProfile data)
        {
            if (data == null)
                return null;

            return new ResultThingProfile()
            {
                RelatedUser = ResultRelatedUser.Create(data.RelatedUser),
                Creator = ResultCreator.Create(data.Creator),
                Owner = ResultOwner.Create(data.Owner),
                Metadata = data.Metadata,
                Type = data.Type
            };
        }
    }
}