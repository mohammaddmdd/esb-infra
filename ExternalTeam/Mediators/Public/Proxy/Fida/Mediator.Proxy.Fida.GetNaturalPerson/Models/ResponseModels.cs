using Mediator.Proxy.Fida.GetNaturalPerson.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Proxy.Fida.GetNaturalPerson.Models
{
    public class NixResponse
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public NixResultData ResultData { get; set; }
    }
}
