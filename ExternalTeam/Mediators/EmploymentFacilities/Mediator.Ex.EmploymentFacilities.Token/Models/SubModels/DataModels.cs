using Newtonsoft.Json;

namespace Mediator.Ex.EmploymentFacilities.Token.Models.SubModels
{
    public class Data
    {
        [JsonProperty("token")]
        public string Token { get; set; }

        [JsonProperty("refreshToken")]
        public string RefreshToken { get; set; }
    }
}
