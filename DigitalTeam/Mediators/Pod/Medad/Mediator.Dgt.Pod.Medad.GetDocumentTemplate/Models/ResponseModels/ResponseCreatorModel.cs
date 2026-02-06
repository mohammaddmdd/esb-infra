using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Medad.GetDocumentTemplate.Models.ResponseModels
{
    public class ResponseCreator
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("ssoId")]
        public long? SsoId { get; set; }

        [JsonProperty("userName")]
        public string UserName { get; set; }

        [JsonProperty("img")]
        public string Img { get; set; }
    }
}