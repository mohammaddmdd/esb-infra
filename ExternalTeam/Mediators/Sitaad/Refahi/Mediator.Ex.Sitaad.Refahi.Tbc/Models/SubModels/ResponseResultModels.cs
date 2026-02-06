using Mediator.Ex.Sitaad.Refahi.Tbc.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Refahi.Tbc.Models.SubModels
{
    /// <summary>
    /// ResponseResult model for TBC Payment Service API.
    /// </summary>
    public class ResponseResult
    {
        [JsonProperty("data")]
        public Data Data { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
