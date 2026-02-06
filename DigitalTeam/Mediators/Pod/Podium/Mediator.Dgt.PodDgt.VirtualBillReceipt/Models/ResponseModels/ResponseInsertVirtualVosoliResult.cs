using Newtonsoft.Json;
namespace Mediator.Dgt.PodDgt.VirtualBillReceipt.Models.ResponseModels
{
    public class ResponseInsertVirtualVosoliResult
    {
        [JsonProperty("responseType")]
        public string ResponseType { get; set; }

        [JsonProperty("responseDesc")]
        public string ResponseDesc { get; set; }
    }
}
