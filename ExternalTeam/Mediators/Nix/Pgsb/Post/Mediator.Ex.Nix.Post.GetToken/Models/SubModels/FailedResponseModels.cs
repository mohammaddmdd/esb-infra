using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Post.GetToken.Models.SubModels
{
    public class FailedResponse
    {
        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }
    }
}
