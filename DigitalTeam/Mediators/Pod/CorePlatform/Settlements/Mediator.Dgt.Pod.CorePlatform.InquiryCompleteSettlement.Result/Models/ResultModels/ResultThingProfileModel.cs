namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Result.Models.ResultModels
{
    public class ResultThingProfile
    {
        public ResultRelatedUser RelatedUser { get; set; }

        public ResultOwner Owner { get; set; }

        public ResultCreator Creator { get; set; }

        public string Type { get; set; }

        public string Metadata { get; set; }
    }
}