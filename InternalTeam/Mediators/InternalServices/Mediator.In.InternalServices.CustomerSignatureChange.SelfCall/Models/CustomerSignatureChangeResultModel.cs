using Newtonsoft.Json;

namespace Mediator.In.InternalServices.CustomerSignatureChange.SelfCall.Models
{
    public class CustomerSignatureChangeResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string CustomerNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IdentificationDocsId { get; set; }
    }
}
