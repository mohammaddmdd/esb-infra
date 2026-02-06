using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Models.ResponseModels
{
    public abstract class ResponseBaseUserInfo
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("ssoId")]
        public string SsoId { get; set; }

        [JsonProperty("ssoIssuerCode")]
        public long? SsoIssuerCode { get; set; }

        [JsonProperty("profileImage")]
        public string ProfileImage { get; set; }
    }
}
