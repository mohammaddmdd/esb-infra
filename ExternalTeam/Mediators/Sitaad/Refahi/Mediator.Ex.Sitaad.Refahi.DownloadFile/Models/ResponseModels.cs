using Mediator.Ex.Sitaad.Refahi.DownloadFile.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Refahi.DownloadFile.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResultResponse Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
