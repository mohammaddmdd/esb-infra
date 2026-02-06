using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Urbanization.SelfDeclaredResidenceInquiry.Models.SubModels
{
    public class ResidentVerification
    {
        [JsonProperty("isVerified")]
        public bool? IsVerified { get; set; }
    }

    public class ResidentVerificationResult
    {
        public bool? IsVerified { get; set; }

        public static ResidentVerificationResult Set(bool? isVerified)
        {
            if (isVerified == null)
                return null;
            return new ResidentVerificationResult
            {
                IsVerified = isVerified
            };
        }
    }
}
