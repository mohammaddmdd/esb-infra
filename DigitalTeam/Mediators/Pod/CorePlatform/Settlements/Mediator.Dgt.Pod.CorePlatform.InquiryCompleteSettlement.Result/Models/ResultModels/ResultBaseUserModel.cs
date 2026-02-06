namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Result.Models.ResultModels
{
    public abstract class ResultBaseUser
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }

        public string ProfileImage { get; set; }
    }
}