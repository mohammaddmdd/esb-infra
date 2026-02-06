namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Result.Models.ResultModels
{
    public class ResultGuild
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public ResultGuildImageInfo ImageInfo { get; set; }

        public bool? Selected { get; set; }
    }
}