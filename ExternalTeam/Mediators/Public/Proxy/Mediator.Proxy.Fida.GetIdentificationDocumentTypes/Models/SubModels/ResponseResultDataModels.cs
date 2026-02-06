using Newtonsoft.Json;

namespace Mediator.Proxy.Fida.GetIdentificationDocumentTypes.Models.SubModels
{
    public class NixResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<NixDataResponse> Data { get; set; }
    }

    public class NixDataResponse
    {
        public long? Id { get; set; }

        public string Title { get; set; }
    }
}
