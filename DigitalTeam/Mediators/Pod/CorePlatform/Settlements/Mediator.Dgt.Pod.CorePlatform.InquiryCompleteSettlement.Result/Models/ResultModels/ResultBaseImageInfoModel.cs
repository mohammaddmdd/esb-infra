namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Result.Models.ResultModels
{
    public abstract class ResultBaseImageInfo
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string HashCode { get; set; }

        public string Description { get; set; }

        public long? ActualWidth { get; set; }

        public long? ActualHeight { get; set; }

        public long? Width { get; set; }

        public long? Height { get; set; }
    }
}