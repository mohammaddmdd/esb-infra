using Mediator.Proxy.Sana.CheckPersonRegisteration.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Proxy.Sana.CheckPersonRegisteration.Models
{
    public class Response
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SanaResultData ResultData { get; set; }
    }
}
