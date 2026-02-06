// Models/SubModels/Data.cs
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Gomrok.WS95.Models.SubModels
{
    public class Data
    {
        [JsonProperty("errorCode")]
        public long? ErrorCode { get; set; }

        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }

        [JsonProperty("data")]
        public DataResponse DataResponse { get; set; }
    }
}
