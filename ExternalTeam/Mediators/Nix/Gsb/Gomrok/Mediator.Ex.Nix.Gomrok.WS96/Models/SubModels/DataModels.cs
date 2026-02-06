using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Gomrok.WS96.Models.SubModels
{
    public class Data
    {      
        
        [JsonProperty("errorCode")]
        public long? ErrorCode { get; set; }
        
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }

        [JsonProperty("data")]
        public InnerData InnerData { get; set; }
    }
}
