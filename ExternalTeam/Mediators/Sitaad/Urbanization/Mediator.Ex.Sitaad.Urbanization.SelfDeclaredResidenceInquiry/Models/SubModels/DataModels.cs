using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Urbanization.SelfDeclaredResidenceInquiry.Models.SubModels
{
    public class Data
    {
        [JsonProperty("isVerified")]
        public bool? IsVerified { get; set; }

    }
}
