using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Fida.GetIdentificationDocumentTypes.Models.SubModels
{
    public class ResultResponse
    {
        [JsonProperty("data")]
        public List<DataResponse> Data { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
