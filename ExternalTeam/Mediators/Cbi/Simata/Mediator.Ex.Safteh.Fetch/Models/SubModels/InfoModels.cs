using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.Fetch.Models.SubModels
{
    public class InfoResponse
    {
        [JsonProperty("multiSignedPdf")]
        public string MultiSignedPdf { get; set; }        
    }
}
