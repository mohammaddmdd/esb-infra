namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
{
    public abstract class ResultBaseImageInfo
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }

        public string ProfileImage { get; set; }
    }
}