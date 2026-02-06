using Mediator.Proxy.Fida.GetLegalPerson.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Proxy.Fida.GetLegalPerson.Models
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
