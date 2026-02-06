
using Mediator.Ex.Sitaad.Military.GetLastConscriptStatusV3.Start.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Military.GetLastConscriptStatusV3.Start.Models
{
    public class Response
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResponseResultData ResultData { get; set; }
    }
}
